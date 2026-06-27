-- eski tabloyu siler
DROP TABLE IF EXISTS kedi_urunleri;

-- Yeni ürünler tablomuzu oluşturuyoruz
CREATE TABLE kedi_urunleri (
    id INT AUTO_INCREMENT PRIMARY KEY, -- Her ürüne otomatik benzersiz bir numara verir (1, 2, 3...)
    urun_adi VARCHAR(150) NOT NULL,    -- Ürünün ismi (Örn: Somonlu Kedi Maması)
    kategori VARCHAR(50) NOT NULL,     -- Kategorisi (Mama, Kum, Oyuncak vb.)
    fiyat DECIMAL(10, 2) NOT NULL,     -- Ürün fiyatı (Örn: 450.00)
    stok_adedi INT NOT NULL            -- Depodaki adet sayısı (Örn: 20)
);


INSERT INTO kedi_urunleri (urun_adi, kategori, fiyat, stok_adedi) 
VALUES ('Somonlu Kedi Maması (12kg)', 'Mama', 450.00, 20);

INSERT INTO kedi_urunleri (urun_adi, kategori, fiyat, stok_adedi) 
VALUES ('Aktif Karbonlu Kedi Kumu 10L', 'Kum', 120.00, 3);