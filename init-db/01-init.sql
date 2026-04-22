-- =====================================================
-- INITIALISATION DE LA BASE DE DONNÉES GESTION STOCK
-- =====================================================

-- Création du schéma pour l'Epic 1
CREATE SCHEMA IF NOT EXISTS stock;

-- Table des catégories
CREATE TABLE IF NOT EXISTS stock.categories (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(100) NOT NULL UNIQUE,
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Table des fournisseurs
CREATE TABLE IF NOT EXISTS stock.fournisseurs (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(150) NOT NULL,
    contact VARCHAR(100),
    email VARCHAR(100),
    telephone VARCHAR(20),
    adresse TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Table des articles
CREATE TABLE IF NOT EXISTS stock.articles (
    id SERIAL PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE,
    nom VARCHAR(200) NOT NULL,
    description TEXT,
    prix_achat DECIMAL(18, 2) NOT NULL DEFAULT 0,
    prix_vente DECIMAL(18, 2) NOT NULL DEFAULT 0,
    quantite_stock INTEGER NOT NULL DEFAULT 0,
    stock_minimum INTEGER NOT NULL DEFAULT 10,
    stock_maximum INTEGER,
    categorie_id INTEGER REFERENCES stock.categories(id) ON DELETE SET NULL,
    fournisseur_id INTEGER REFERENCES stock.fournisseurs(id) ON DELETE SET NULL,
    unite_mesure VARCHAR(20) DEFAULT 'unité',
    est_actif BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Table des mouvements de stock
CREATE TABLE IF NOT EXISTS stock.mouvements_stock (
    id SERIAL PRIMARY KEY,
    article_id INTEGER NOT NULL REFERENCES stock.articles(id) ON DELETE CASCADE,
    type_mouvement VARCHAR(20) NOT NULL CHECK (type_mouvement IN ('ENTREE', 'SORTIE', 'AJUSTEMENT')),
    quantite INTEGER NOT NULL,
    quantite_avant INTEGER NOT NULL,
    quantite_apres INTEGER NOT NULL,
    motif TEXT,
    reference_document VARCHAR(100),
    utilisateur_id INTEGER,
    date_mouvement TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Table des alertes de stock
CREATE TABLE IF NOT EXISTS stock.alertes_stock (
    id SERIAL PRIMARY KEY,
    article_id INTEGER NOT NULL REFERENCES stock.articles(id) ON DELETE CASCADE,
    type_alerte VARCHAR(20) NOT NULL CHECK (type_alerte IN ('STOCK_MIN', 'STOCK_MAX', 'RUPTURE')),
    message TEXT NOT NULL,
    est_lue BOOLEAN DEFAULT FALSE,
    date_alerte TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Index pour optimiser les performances
CREATE INDEX IF NOT EXISTS idx_articles_categorie ON stock.articles(categorie_id);
CREATE INDEX IF NOT EXISTS idx_articles_fournisseur ON stock.articles(fournisseur_id);
CREATE INDEX IF NOT EXISTS idx_articles_code ON stock.articles(code);
CREATE INDEX IF NOT EXISTS idx_mouvements_article ON stock.mouvements_stock(article_id);
CREATE INDEX IF NOT EXISTS idx_mouvements_date ON stock.mouvements_stock(date_mouvement);
CREATE INDEX IF NOT EXISTS idx_alertes_article ON stock.alertes_stock(article_id);
CREATE INDEX IF NOT EXISTS idx_alertes_non_lues ON stock.alertes_stock(est_lue) WHERE est_lue = FALSE;

-- Fonction pour mettre à jour le timestamp updated_at
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Triggers pour mettre à jour automatiquement updated_at
CREATE TRIGGER update_categories_updated_at BEFORE UPDATE ON stock.categories
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_fournisseurs_updated_at BEFORE UPDATE ON stock.fournisseurs
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_articles_updated_at BEFORE UPDATE ON stock.articles
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

-- Données de test initiales
INSERT INTO stock.categories (nom, description) VALUES
    ('Électronique', 'Produits électroniques et high-tech'),
    ('Bureautique', 'Fournitures de bureau'),
    ('Mobilier', 'Mobilier de bureau'),
    ('Informatique', 'Matériel informatique'),
    ('Consommables', 'Produits consommables')
ON CONFLICT (nom) DO NOTHING;

INSERT INTO stock.fournisseurs (nom, contact, email, telephone, adresse) VALUES
    ('TechPlus SARL', 'M. Dupont', 'contact@techplus.com', '+221 77 123 45 67', 'Dakar, Sénégal'),
    ('BureauMax', 'Mme Diallo', 'info@bureaumax.sn', '+221 76 987 65 43', 'Thiès, Sénégal'),
    ('InfoPro', 'M. Ndiaye', 'contact@infopro.com', '+221 70 111 22 33', 'Dakar, Sénégal')
ON CONFLICT DO NOTHING;

INSERT INTO stock.articles (code, nom, description, prix_achat, prix_vente, quantite_stock, stock_minimum, categorie_id, fournisseur_id, unite_mesure) VALUES
    ('ART-001', 'Ordinateur portable HP', 'PC portable HP 15.6"', 350000, 450000, 15, 5, 4, 1, 'unité'),
    ('ART-002', 'Souris sans fil', 'Souris optique sans fil USB', 5000, 8000, 50, 20, 4, 1, 'unité'),
    ('ART-003', 'Clavier mécanique', 'Clavier gaming mécanique RGB', 25000, 35000, 25, 10, 4, 1, 'unité'),
    ('ART-004', 'Ramette papier A4', 'Ramette 500 feuilles A4 80g', 2500, 3500, 100, 50, 2, 2, 'ramette'),
    ('ART-005', 'Stylos bille (boîte)', 'Boîte de 50 stylos bille bleu', 3000, 4500, 30, 15, 2, 2, 'boîte')
ON CONFLICT (code) DO NOTHING;
