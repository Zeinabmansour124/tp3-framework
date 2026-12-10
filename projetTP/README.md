1)Pourquoi l'erreur InvalidOperationException se produit-elle au lancement ?
AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)), ASP.NET va essayer de créer un GenericRepository. Mais ton projet a DEUX DbContext (ApplicationDbContext et RentalDbContext). ASP.NET ne sait pas lequel injecter dans le constructeur GenericRepository(TContext context). Il lève une exception car il ne peut pas deviner le type à donner au paramètre.
La solution (que nous venons d'appliquer) : Ajouter un paramètre de type supplémentaire TContext à la classe générique.

2)Pourquoi IReviewRepository (MongoDB) n'hérite pas de IGenericRepository<T> ?
Parce que IGenericRepository<T> est conçu pour Entity Framework Core (il utilise DbSet et SaveChangesAsync). MongoDB utilise le MongoDB.Driver et manipule des IMongoCollection. Les méthodes sont complètement différentes (ex: InsertOneAsync au lieu de AddAsync). Faire hériter le repository MongoDB du générique casserait l'abstraction.


3)Pourquoi une requête LINQ Join entre les deux ne peut-elle pas être traduite en un seul SQL ?

Parce qu'Entity Framework Core traduit le LINQ en SQL spécifique au fournisseur (MySQL) d'une seule connexion. Comme Movie est dans ApplicationDbContext et Rental dans RentalDbContext, ils pointent vers deux chaînes de connexion différentes (deux bases de données distinctes). EF Core ne peut pas générer un JOIN SQL qui traverse deux serveurs ou deux bases sans un système de tables liées (Linked Servers), ce qui n'est pas supporté nativement par EF Core.


4)Quelle stratégie adopter et comment éviter le "N+1" ?

On adopte la stratégie en deux requêtes :

On récupère toutes les locations (1 requête).

On récupère tous les films concernés en utilisant un Contains sur les IDs (1 requête).

Le problème du "N+1" (à éviter absolument) : Ce serait de faire une boucle foreach sur les locations, et de faire un _movieRepo.GetByIdAsync(r.MovieId) à l'intérieur. Si un client a 50 locations, cela générerait 1 requête pour les locations + 50 requêtes pour les films = 51 requêtes SQL au lieu de 2. C'est très mauvais pour les performances.

5)Que se passe-t-il si on enregistre MovieService en Singleton ?

Si on écrit builder.Services.AddSingleton<IMovieService, MovieService>();, l'application va planter au démarrage avec une exception de type InvalidOperationException: Cannot consume scoped service 'IMovieRepository' from singleton 'IMovieService'

6)Où placer Identity ? (CatalogDbContext, RentalDbContext, ou AppIdentityDbContext ?)
Il faut créer un troisième contexte dédié : AppIdentityDbContext.

Pourquoi ? Parce que la sécurité (utilisateurs, mots de passe, rôles) est une responsabilité totalement différente du catalogue (films) ou des locations. Si tu mets les tables Identity dans le CatalogDbContext, tu pollues ta base catalogue avec des tables qui n'ont rien à voir. En séparant, tu respectes le principe de responsabilité unique (SRP). De plus, cela permet de changer de fournisseur d'identité sans impacter le reste de l'application.

7)Que se passe-t-il si on inverse UseAuthentication() et UseAuthorization() ?
Si UseAuthorization est placé avant UseAuthentication, le serveur va vérifier les droits d'accès (via le cookie) avant d'avoir décodé ce cookie et identifié l'utilisateur. Résultat : pour ASP.NET, l'utilisateur est considéré comme "Anonyme" (même s'il est connecté). Toute page protégée le redirigera vers la page de login en boucle. L'ordre est strict : on s'authentifie d'abord, puis on autorise.

8)Que se passe-t-il si la seconde écriture échoue ?
Les deux bases n'étant pas dans la même transaction, si l'utilisateur est créé dans Identity (base 1) mais que la création du client échoue (base 2), on se retrouve avec un utilisateur qui n'a pas de CustomerId.

Les deux stratégies :

Compensation (implémentée ci-dessus) : Si la création du client échoue, on exécute une action "inverse" (supprimer l'utilisateur dans Identity) pour annuler l'opération partielle.

Création paresseuse (Lazy creation) : On ne crée pas le client à l'inscription. On le crée la première fois que l'utilisateur clique sur "Louer un film" (dans le RentalService)

9)Différence de comportement HTTP entre un utilisateur non connecté et un utilisateur connecté sans le bon rôle :

Utilisateur non connecté : S'il tente d'accéder à une page [Authorize(Roles = "Admin")], le middleware d'authentification le redirige (Code HTTP 302 Found) vers la page de Login (/Identity/Account/Login?ReturnUrl=...).

Utilisateur connecté sans le bon rôle (ex: un client qui tente d'aller sur Genre/Create) : Le middleware sait qu'il est connecté mais n'a pas le rôle. Il renvoie une erreur 403 Forbidden (Accès refusé) via la page AccessDenied

10)Comment le film peut-il être loué deux fois ?
Si le client A et le client B cliquent sur "Louer" à la même milliseconde, les deux requêtes arrivent au serveur. Le serveur vérifie IsAvailable pour A (c'est Vrai), et vérifie pour B (c'est encore Vrai, car la base n'a pas encore été mise à jour). Les deux vont passer et enregistrer deux locations.

11) La faille (IDOR - Insecure Direct Object Reference) :
Si on crée une action comme celle-ci : public async Task<IActionResult> Details(int id)
{
    var rental = await _rentalRepo.GetByIdAsync(id);
    return View(rental);
}

Le client A (qui a la location N°5) peut changer l'URL en /Rental/Details/6. S'il n'y a pas de vérification, il verra la location du client B. C'est une faille de référence directe non sécurisée (IDOR).

La correction :
Il faut toujours vérifier la propriété côté serveur.
public async Task<IActionResult> Details(int id)
{
    var user = await _userManager.GetUserAsync(User);
    
    // On récupère la location SEULEMENT SI elle appartient au client connecté
    var rental = await _rentalRepo.Query()
        .FirstOrDefaultAsync(r => r.Id == id && r.CustomerId == user.CustomerId);

    if (rental == null) 
        return NotFound(); // Ou Forbid() pour un code 403

    return View(rental);
}