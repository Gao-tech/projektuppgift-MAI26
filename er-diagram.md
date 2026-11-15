# E/R-diagram

Visas som diagram på GitHub eller i VS Code (med Mermaid-tillägg).
Till inlämningen: exportera som bild eller PDF, t.ex. via <https://mermaid.live>.

```mermaid
erDiagram
    ORT ||--o{ BOENDE : "har"
    BOENDE ||--|{ RUM : "har"
    RUM ||--o{ BOKNING : "bokas i"
    KUND ||--o{ BOKNING : "gör"

    ORT {
        int id PK
        text namn "UNIQUE"
    }
    BOENDE {
        int id PK
        text namn
        int ort_id FK
        int pool "0 eller 1"
        int restaurang "0 eller 1"
        int avstand_strand "meter"
        int avstand_centrum "meter"
        int omdome "1-5"
    }
    RUM {
        int id PK
        int boende_id FK
        text rumsnummer "UNIQUE med boende_id"
        int max_personer
        int pris_per_natt
    }
    KUND {
        int id PK
        text fornamn
        text efternamn
        text telefon
        text epost "UNIQUE"
    }
    BOKNING {
        int id PK "bokningsnummer"
        int kund_id FK
        int rum_id FK
        text incheckning
        text utcheckning
        int antal_personer
    }
```

## Relationer

- En **ort** kan ha många boenden. Ett boende ligger på en ort.
- Ett **boende** har ett eller flera rum. Ett rum hör till ett boende.
- En **kund** kan ha många bokningar. En bokning hör till en kund.
- Ett **rum** kan ha många bokningar (olika datum). En bokning gäller ett rum.
