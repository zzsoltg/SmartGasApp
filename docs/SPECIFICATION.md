# SmartGasApp — Online gázóra bejelentő

**Specifikáció**
**Webfejlesztési keretrendszerek — Projektmunka**
**Blazor alapú alkalmazás**
**2026**

---

## 1. Projekt leírás

A SmartGasApp egy online gázóra bejelentő rendszer, amely lehetővé teszi a felhasználóknak, hogy otthoni gázóráikat regisztrálják, a mérőállásokat digitálisan bejelentsék, és nyomon kövessék a számlázást. A célközönség az egyéni fogyasztók és a szolgáltató ügyfélszolgálata; a megoldás csökkenti a telefonos ügyintézés igényét, átláthatóvá teszi a beadott mérőállásokat, és minimalizálja az adminisztrációs hibákat.

### 1.1. Technológiai stack

- **Blazor** (ASP.NET Core) – kliens és szerver oldali felület
- **ASP.NET Core Web API** – üzleti logika és adat-hozzáférés
- **Entity Framework Core + SQL adatbázis** – relációs adattárolás
- **Identity / JWT** – autentikáció és autorizáció
- **Docker** (cél) – telepítés és futtatás egységes környezetben

---

## 2. Felhasználói szerepkörök

### 2.1. Ügyfél (fogyasztó)

- Saját fiók regisztrációja és bejelentkezés
- Saját gázórák regisztrálása (cím, mérő gyári szám)
- Mérőállások rögzítése, fotó feltöltése (opcionális)
- Előző mérőállások és beküldési státusz megtekintése
- Számlák megtekintése, letöltése (PDF/nyomtatási nézet)
- Értesítések olvasása (pl. esedékes bejelentés, elutasítás oka)

### 2.2. Ügyintéző / Admin

- Összes ügyfél- és mérőadat áttekintése
- Mérőállás-bejelentések jóváhagyása vagy elutasítása indoklással
- Számlagenerálás indítása (mérőállás alapján)
- Felhasználói fiókok és jogosultságok kezelése
- Rendszerbeállítások (pl. elfogadott beküldési időablak, kötelező fotó szabály)

---

## 3. Funkcionális követelmények (modulonként)

### 3.1. Hitelesítés és fiókkezelés
1. Regisztráció e-mail + jelszó + alapadatok (név, telefonszám).
2. Bejelentkezés e-mail + jelszó párossal, visszatérő felhasználóknál „maradjak bejelentkezve”.
3. Jelszócsere és jelszó-visszaállítás e-mailes tokennel.
4. Profiladatok (név, telefonszám, számlázási cím) módosítása.

### 3.2. Gázóra-kezelés
5. Új gázóra felvétele (gyári szám, helyszín, cím, kezdő állás).
6. Gázóra adatainak módosítása vagy archiválása (pl. csere esetén).
7. Egy felhasználó több gázórát is kezelhet, minden óra külön azonosítóval.

### 3.3. Mérőállás-bejelentés
8. Mérőállás rögzítése gázóránként (állás, fotó, dátum).
9. Alapvalidáció: állás nem lehet kisebb az előző elfogadott értéknél; kötelező mezők ellenőrzése.
10. Beküldés után a bejelentés „függőben” státuszt kap, amíg az ügyintéző jóvá nem hagyja.

### 3.4. Számlázás és előzmények
11. Jóváhagyott mérőállásból számlázási rekord készül (fogyasztás kalkuláció, árazás).
12. Felhasználó letöltheti vagy megtekintheti a számlát (PDF/nyomtatási nézet).
13. Mérőállás és számlatörténet időrendi listában áttekinthető, szűrhető gázóránként.

### 3.5. Értesítések és státuszok
14. A rendszer értesítést küld (UI + e-mail) beküldési határidő közeledtekor, jóváhagyásról vagy elutasításról.
15. Elutasítás esetén az ügyfél indoklást lát, és új mérőállást küldhet be.

### 3.6. Adminisztráció
16. Ügyintéző listázza a beérkezett mérőállásokat státusz szerint (függőben/jóváhagyva/elutasítva).
17. Jóváhagyás/elutasítás során státuszváltás és opcionális megjegyzés rögzíthető.
18. Riportszerű kimutatás: beküldések száma időszakonként, elutasítási arány, top hibák.

---

## 4. Nem-funkcionális követelmények

1. **Biztonság**: Jelszó hash (ASP.NET Identity), JWT alapú session; role-based autorizáció (Ügyfél, Admin).
2. **Adatintegritás**: Validáció kliensen és szerveren; tranzakciók a mérőállás + számla mentésekor.
3. **Teljesítmény**: Listaoldalak lapozott API-val; cache-elt törzsadatok (pl. tarifák).
4. **Elérhetőség**: Reszponzív UI (mobil/desktop), minimum AA kontraszt; hibabarát üzenetek.
5. **Auditálás**: Műveleti naplózás (ki, mikor, milyen állapotot váltott).
6. **Üzemeltetés**: Konténerizálható futtatás, környezeti változós konfiguráció (DB connection string, JWT secret).

---

## 5. Képernyőlista / sitemap

- **Nyilvános**: Bejelentkezés, Regisztráció, Jelszó-visszaállítás.
- **Fő alkalmazás (auth után)**:
  - **Dashboard**: összefoglaló kártyák (aktív gázórák, esedékes bejelentés, friss értesítések).
  - **Gázóráim**: lista + „Új gázóra” űrlap, óra részletek (cím, gyári szám, státusz).
  - **Mérőállás bejelentés**: űrlap adott órához, előző állás megjelenítése, fotó feltöltés.
  - **Előzmények**: mérőállás-lista szűrővel (időszak, státusz), részletes nézet.
  - **Számlák**: számlalistázás, részletek, letöltés.
  - **Értesítések**: olvasatlan/olvasott státusz, link vissza a releváns oldalra.
  - **Profil**: személyes adatok, jelszócsere, számlázási cím.
- **Admin felület**:
  - **Beérkezett bejelentések**: státusz szerinti lista, részletek, jóváhagyás/elutasítás indoklással.
  - **Felhasználók**: alapadatok, órák száma, utolsó bejelentés dátuma.
  - **Riportok**: aggregált kimutatások, export (CSV/PDF).

Navigáció: Bejelentkezés után a fő menü a Dashboardra visz, innen érhetőek el a gázóra-, mérőállás-, számla- és értesítés-oldalak; admin felhasználó külön „Admin” menüpontot lát a moderációs és riport nézetekkel.
