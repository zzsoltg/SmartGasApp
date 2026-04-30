# Adatmodell — SmartGasApp

Az adatmodell a gázóra bejelentő folyamatot írja le. A cél az, hogy a felhasználók több gázórát is kezelhessenek, mérőállást küldhessenek be, az ügyintéző pedig jóváhagyhassa azokat és számlát generálhasson.

## Entitások és mezők

### 1. Felhasználó
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| Email | string | Egyedi bejelentkezési azonosító |
| JelszóHash | string | ASP.NET Identity által kezelt hash |
| Név | string | Megjelenített név |
| Telefonszám | string | Kapcsolattartási adat |
| Szerep | enum (Ügyfél, Admin) | Jogosultság |

### 2. Cím
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| Ország | string | ISO kód vagy szöveg |
| Irányítószám | string | Postai irányítószám |
| Város | string | Település |
| UtcaHázszám | string | Utca, házszám, épület |
| ÜgyfélId | GUID (FK) | Kapcsolat a Felhasználóhoz |

### 3. Gázóra
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| GyariSzam | string | Szolgáltatói azonosító |
| Elhelyezes | string | Helyiség/pozíció a címen belül (pl. „konyha”) |
| KezdoAllas | decimal | Átvételkori állás |
| Aktiv | bool | Aktív-e az óra (false esetén archivált) |
| CimId | GUID (FK) | Hivatkozás a címre |
| UgyfelId | GUID (FK) | Tulajdonos felhasználó |

### 4. Mérőállás
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| MeresDatum | datetime | Mérőállás dátuma |
| Ertek | decimal | Bejelentett állás |
| FotoUrl | string | Opcionális fotó elérési út |
| Statusz | enum (Függőben, Jóváhagyva, Elutasítva) | Jóváhagyási státusz |
| Megjegyzes | string | Admin megjegyzés/elutasítás oka |
| GazoraId | GUID (FK) | Kapcsolat a gázórához |
| BekuldoId | GUID (FK) | Ki küldte be |

### 5. Számla
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| IdoszakKezdete | datetime | Számlázott időszak kezdete |
| IdoszakVege | datetime | Számlázott időszak vége |
| Fogyasztas | decimal | m³ fogyasztás |
| Osszeg | decimal | Fizetendő összeg |
| FizetesiHatarido | datetime | Esedékesség |
| PdfUrl | string | Letölthető dokumentum |
| MeresId | GUID (FK) | A jóváhagyott mérőállás |
| GazoraId | GUID (FK) | Érintett gázóra |

### 6. Értesítés
| Mező | Típus | Leírás |
| --- | --- | --- |
| Id | GUID | Elsődleges kulcs |
| Tipus | enum (Rendszer, Jóváhagyás, Elutasítás, Határidő) | Értesítés típusa |
| Uzenet | string | Rövid szöveg |
| Olvasott | bool | Megjelenített-e már |
| Letrehozva | datetime | Létrehozás ideje |
| UgyfelId | GUID (FK) | Címzett felhasználó |
| KapcsolodoMeresId | GUID (FK, opcionális) | Hivatkozott mérőállás |

## Kapcsolatok (szövegesen)

- **Felhasználó 1 : N Cím** — egy ügyfél több számlázási címet is megadhat, de alapértelmezett címe kötelező.
- **Felhasználó 1 : N Gázóra** — egy felhasználó több gázórát kezelhet, minden óra egy címhez kötött.
- **Gázóra 1 : N Mérőállás** — minden bejelentés egy gázórához tartozik; a státusz követi a moderációt.
- **Mérőállás 1 : 0..1 Számla** — egy jóváhagyott mérőállásból készülhet számla; elutasított állásból nem.
- **Felhasználó 1 : N Értesítés** — minden értesítés egy ügyfélhez kötött; opcionálisan egy mérőálláshoz kapcsolódik.
- **Admin jóváhagyás** — az admin felhasználó a mérőállás státuszát módosítja, az audit naplóban rögzítjük (külön táblában vagy EF audit trail-ben).
