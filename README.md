# 📦 Epic 1 - Gestion des Articles et du Stock

Backend .NET 8 + PostgreSQL + Docker pour la gestion des articles et du stock.

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Gateway (Ocelot)                        │
│              Port: 5000 - Route vers APIs                   │
└─────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────────┼─────────────────────┐
        ▼                     ▼                     ▼
┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│  Auth.API    │    │ Article.API  │    │  Stock.API   │
│   Port:5001  │    │   Port:5002  │    │   Port:5003  │
└──────────────┘    └──────────────┘    └──────────────┘
        │                     │                     │
        └─────────────────────┼─────────────────────┘
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    Couche Service                           │
│         (Logique métier, DTOs, Validations)                │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      Couche DAL                             │
│         (Repositories, Unit of Work, EF Core)              │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      Couche Core                            │
│              (Entités, Interfaces, Enums)                  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   PostgreSQL (Docker)                       │
│                    Port: 5432                               │
└─────────────────────────────────────────────────────────────┘
```

## 📁 Structure du projet

```
GestionStock/
├── docker-compose.yml              # Configuration Docker
├── init-db/
│   └── 01-init.sql                 # Script d'initialisation PostgreSQL
├── create-solution.ps1             # Script de création de la solution
├── test-api.ps1                    # Script de test des APIs
│
├── Core/                           # Entités et modèles
│   ├── Core.csproj
│   └── Entities/
│       ├── Article.cs
│       ├── Categorie.cs
│       ├── Fournisseur.cs
│       ├── MouvementStock.cs
│       ├── StockAlerte.cs
│       ├── TypeMouvementStock.cs
│       └── TypeAlerteStock.cs
│
├── DAL/                            # Data Access Layer
│   ├── DAL.csproj
│   ├── GestionStockDbContext.cs
│   ├── IUnitOfWork.cs
│   ├── UnitOfWork.cs
│   ├── IRepository/
│   │   └── IRepositoryAsync.cs
│   ├── Repository/
│   │   └── RepositoryAsync.cs
│   └── Injections/
│       └── RepositoryInjectionModule.cs
│
├── Service/                        # Logique métier
│   ├── Service.csproj
│   ├── IService/
│   │   ├── IArticleService.cs
│   │   ├── ICategorieService.cs
│   │   └── IMouvementStockService.cs
│   ├── Service/
│   │   ├── ArticleService.cs
│   │   ├── CategorieService.cs
│   │   └── MouvementStockService.cs
│   ├── DTO/
│   │   ├── ArticleDto.cs
│   │   ├── ArticleCreateDto.cs
│   │   ├── ArticleUpdateDto.cs
│   │   ├── CategorieDto.cs
│   │   ├── MouvementStockDto.cs
│   │   └── StockStatisticsDto.cs
│   └── Common/
│       ├── Mappings/
│       │   └── MappingProfile.cs
│       └── DependencyInjection.cs
│
├── Article.API/                    # API Articles & Catégories
│   ├── Article.API.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Dockerfile
│   └── Controllers/
│       ├── ArticlesController.cs
│       └── CategoriesController.cs
│
└── Stock.API/                      # API Mouvements de Stock
    ├── Stock.API.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Dockerfile
    └── Controllers/
        └── MouvementsStockController.cs
```

## 🚀 Démarrage rapide

### 1. Créer la solution

```powershell
# Exécuter le script de création
.\create-solution.ps1
```

Ou manuellement :

```bash
# Créer la solution
dotnet new sln -n GestionStock

# Créer les projets
dotnet new classlib -n Core -f net8.0
dotnet new classlib -n DAL -f net8.0
dotnet new classlib -n Service -f net8.0
dotnet new webapi -n Article.API -f net8.0
dotnet new webapi -n Stock.API -f net8.0

# Ajouter les packages et références...
```

### 2. Copier les fichiers de code

Copier tous les fichiers `.cs` dans leurs dossiers respectifs.

### 3. Lancer Docker<

```bash
# Démarrer tous les services
docker-compose up -d

# Vérifier les conteneurs
docker-compose ps

# Voir les logs
docker-compose logs -f
```

### 4. Tester les APIs

```powershell
# Exécuter les tests
.\test-api.ps1
```

Ou avec curl :

```bash
# Liste des articles
curl http://localhost:5002/api/articles

# Articles paginés
curl "http://localhost:5002/api/articles/paged?pageNumber=1&pageSize=10"

# Créer un article
curl -X POST http://localhost:5002/api/articles \
  -H "Content-Type: application/json" \
  -d '{"code":"ART-010","nom":"Test","prixAchat":100,"prixVente":150,"quantiteStock":10}'

# Entrée de stock
curl -X POST "http://localhost:5003/api/mouvementsstock/entree?articleId=1&quantite=5"

# Sortie de stock
curl -X POST "http://localhost:5003/api/mouvementsstock/sortie?articleId=1&quantite=3"
```

## 📚 Documentation Swagger

- **Article API** : http://localhost:5002/swagger
- **Stock API** : http://localhost:5003/swagger

## 🗄️ Accès PostgreSQL

- **Host** : localhost
- **Port** : 5432
- **Database** : GestionStockDB
- **Username** : admin
- **Password** : admin123

### pgAdmin
- **URL** : http://localhost:5050
- **Email** : admin@gestionstock.com
- **Password** : admin123

## 📋 Endpoints disponibles

### Article API (Port 5002)

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/articles` | Liste tous les articles |
| GET | `/api/articles/paged` | Articles paginés avec filtres |
| GET | `/api/articles/{id}` | Détails d'un article |
| GET | `/api/articles/code/{code}` | Article par code |
| POST | `/api/articles` | Créer un article |
| PUT | `/api/articles/{id}` | Modifier un article |
| DELETE | `/api/articles/{id}` | Supprimer un article |
| GET | `/api/articles/alertes/en-alerte` | Articles en alerte |
| GET | `/api/articles/alertes/en-rupture` | Articles en rupture |
| GET | `/api/articles/statistics` | Statistiques du stock |
| GET | `/api/categories` | Liste des catégories |
| POST | `/api/categories` | Créer une catégorie |
| PUT | `/api/categories/{id}` | Modifier une catégorie |
| DELETE | `/api/categories/{id}` | Supprimer une catégorie |

### Stock API (Port 5003)

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/mouvementsstock` | Liste des mouvements |
| GET | `/api/mouvementsstock/{id}` | Détails d'un mouvement |
| GET | `/api/mouvementsstock/article/{id}` | Mouvements d'un article |
| GET | `/api/mouvementsstock/date-range` | Mouvements par période |
| POST | `/api/mouvementsstock` | Créer un mouvement |
| POST | `/api/mouvementsstock/entree` | Entrée de stock |
| POST | `/api/mouvementsstock/sortie` | Sortie de stock |
| POST | `/api/mouvementsstock/ajustement` | Ajustement de stock |
| GET | `/api/mouvementsstock/alertes` | Alertes de stock |
| POST | `/api/mouvementsstock/alertes/{id}/lire` | Marquer alerte lue |
| GET | `/api/mouvementsstock/summary` | Résumé des mouvements |

## 🛠️ Commandes Docker utiles

```bash
# Démarrer tous les services
docker-compose up -d

# Rebuild après modification
docker-compose up -d --build

# Voir les logs
docker-compose logs -f

# Arrêter tous les services
docker-compose down

# Reset complet (base de données incluse)
docker-compose down -v
docker-compose up -d

# Accéder au conteneur PostgreSQL
docker exec -it gestionstock-postgres psql -U admin -d GestionStockDB

# Liste des conteneurs
docker ps
```

## 📊 Fonctionnalités implémentées

✅ **Gestion des articles**
- CRUD complet
- Recherche et pagination
- Filtrage par catégorie
- Filtrage par statut d'alerte

✅ **Gestion des catégories**
- CRUD complet
- Validation des contraintes

✅ **Gestion des fournisseurs**
- Modèle de données
- Relations avec articles

✅ **Mouvements de stock**
- Entrées de stock
- Sorties de stock (avec validation)
- Ajustements d'inventaire
- Historique complet

✅ **Alertes de stock**
- Détection automatique
- Alertes de stock minimum
- Alertes de rupture
- Marquage comme lues

✅ **Statistiques**
- Nombre total d'articles
- Articles en alerte/rupture
- Valeur totale du stock
- Résumé des mouvements

## 🔧 Technologies utilisées

- **.NET 8** - Framework backend
- **Entity Framework Core 8** - ORM
- **PostgreSQL 16** - Base de données
- **Docker & Docker Compose** - Conteneurisation
- **AutoMapper** - Mapping DTOs
- **Swagger** - Documentation API
- **pgAdmin** - Interface PostgreSQL

## 📝 Notes

- Les articles supprimés sont marqués comme inactifs (soft delete)
- Les mouvements de stock sont enregistrés dans des transactions
- Les alertes sont créées automatiquement lors des mouvements
- Les codes d'articles doivent être uniques
- Les noms de catégories doivent être uniques
