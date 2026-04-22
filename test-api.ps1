# Script de test des APIs GestionStock Epic 1
# Ce script teste tous les endpoints des APIs

$baseUrlArticle = "http://localhost:5002"
$baseUrlStock = "http://localhost:5003"

function Write-Section($title) {
    Write-Host ""
    Write-Host "=========================================" -ForegroundColor Cyan
    Write-Host "  $title" -ForegroundColor Cyan
    Write-Host "=========================================" -ForegroundColor Cyan
    Write-Host ""
}

function Test-Endpoint($method, $url, $description) {
    Write-Host "$description" -ForegroundColor Yellow
    Write-Host "$method $url" -ForegroundColor Gray
    try {
        $response = Invoke-RestMethod -Method $method -Uri $url -ErrorAction Stop
        Write-Host "✅ Succès" -ForegroundColor Green
        return $response
    }
    catch {
        Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# ========== TEST ARTICLE API ==========
Write-Section "TEST ARTICLE API"

# Récupérer tous les articles
Test-Endpoint "GET" "$baseUrlArticle/api/articles" "1. Liste de tous les articles"

# Récupérer avec pagination
Test-Endpoint "GET" "$baseUrlArticle/api/articles/paged?pageNumber=1&pageSize=5" "2. Articles paginés"

# Rechercher des articles
Test-Endpoint "GET" "$baseUrlArticle/api/articles/paged?searchTerm=ordinateur" "3. Recherche d'articles"

# Récupérer un article par ID
Test-Endpoint "GET" "$baseUrlArticle/api/articles/1" "4. Article par ID"

# Articles en alerte
Test-Endpoint "GET" "$baseUrlArticle/api/articles/alertes/en-alerte" "5. Articles en alerte"

# Articles en rupture
Test-Endpoint "GET" "$baseUrlArticle/api/articles/alertes/en-rupture" "6. Articles en rupture"

# Statistiques
Test-Endpoint "GET" "$baseUrlArticle/api/articles/statistics" "7. Statistiques du stock"

# Toutes les catégories
Test-Endpoint "GET" "$baseUrlArticle/api/categories" "8. Liste des catégories"

# ========== TEST STOCK API ==========
Write-Section "TEST STOCK API"

# Tous les mouvements
Test-Endpoint "GET" "$baseUrlStock/api/mouvementsstock" "9. Liste des mouvements de stock"

# Mouvements d'un article
Test-Endpoint "GET" "$baseUrlStock/api/mouvementsstock/article/1" "10. Mouvements d'un article"

# Alertes
Test-Endpoint "GET" "$baseUrlStock/api/mouvementsstock/alertes" "11. Alertes de stock"

# Alertes non lues
Test-Endpoint "GET" "$baseUrlStock/api/mouvementsstock/alertes?nonLuesOnly=true" "12. Alertes non lues"

Write-Section "TESTS TERMINÉS"
Write-Host "Pour tester les POST/PUT/DELETE, utilisez Swagger UI:" -ForegroundColor Yellow
Write-Host "  - Article API: http://localhost:5002/swagger" -ForegroundColor White
Write-Host "  - Stock API: http://localhost:5003/swagger" -ForegroundColor White
Write-Host ""
