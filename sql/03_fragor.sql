
SELECT r.id, b.namn, o.namn AS ort, r.rumsnummer, r.max_personer, r.pris_per_natt, b.omdome
FROM rum r
JOIN boende b ON b.id = r.boende_id
JOIN ort o ON o.id = b.ort_id
WHERE o.namn = 'Ystad'
  AND r.max_personer >= 2
  AND (0 = 0 OR b.pool = 1)
  AND (0 = 0 OR b.restaurang = 1)
  AND (-1 = -1 OR b.avstand_strand <= -1)
  AND (-1 = -1 OR b.avstand_centrum <= -1)
  AND NOT EXISTS (
      SELECT 1 FROM bokning bo
      WHERE bo.rum_id = r.id
        AND bo.incheckning < '2026-12-13'   
        AND bo.utcheckning > '2026-12-10'   
  )
ORDER BY r.pris_per_natt ASC;

SELECT r.id, b.namn, o.namn AS ort, r.rumsnummer, r.max_personer, r.pris_per_natt, b.omdome
FROM rum r
JOIN boende b ON b.id = r.boende_id
JOIN ort o ON o.id = b.ort_id
WHERE o.namn = 'Ystad'
  AND r.max_personer >= 2
  AND (1 = 0 OR b.pool = 1)
  AND (1 = 0 OR b.restaurang = 1)
  AND (500 = -1 OR b.avstand_strand <= 500)
  AND (-1 = -1 OR b.avstand_centrum <= -1)
  AND NOT EXISTS (
      SELECT 1 FROM bokning bo
      WHERE bo.rum_id = r.id
        AND bo.incheckning < '2026-12-13'
        AND bo.utcheckning > '2026-12-10'
  )
ORDER BY b.omdome DESC, r.pris_per_natt ASC;

SELECT r.id, b.namn, r.rumsnummer
FROM rum r
JOIN boende b ON b.id = r.boende_id
JOIN ort o ON o.id = b.ort_id
WHERE o.namn = 'Malmö'
  AND r.max_personer >= 6
  AND NOT EXISTS (
      SELECT 1 FROM bokning bo
      WHERE bo.rum_id = r.id
        AND bo.incheckning < '2026-12-10'
        AND bo.utcheckning > '2026-12-08'
  );


SELECT COUNT(*) FROM bokning
WHERE rum_id = 2 AND incheckning < '2026-12-19' AND utcheckning > '2026-12-16';


SELECT bo.id, b.namn, r.rumsnummer, bo.incheckning, bo.utcheckning, bo.antal_personer,
       CAST(julianday(bo.utcheckning) - julianday(bo.incheckning) AS INTEGER) AS natter,
       CAST(julianday(bo.utcheckning) - julianday(bo.incheckning) AS INTEGER) * r.pris_per_natt AS totalpris
FROM bokning bo
JOIN rum r ON r.id = bo.rum_id
JOIN boende b ON b.id = r.boende_id
WHERE bo.kund_id = 1
ORDER BY bo.incheckning;

SELECT r.max_personer FROM bokning bo JOIN rum r ON r.id = bo.rum_id WHERE bo.id = 1;

SELECT a.id, b.id, a.rum_id
FROM bokning a
JOIN bokning b ON a.rum_id = b.rum_id AND a.id < b.id
WHERE a.incheckning < b.utcheckning AND a.utcheckning > b.incheckning;


SELECT bo.id FROM bokning bo JOIN rum r ON r.id = bo.rum_id
WHERE bo.antal_personer > r.max_personer;
