# Komponens-terv — SmartGasApp (Blazor)

Az alábbi terv a fő komponenseket, azok hierarchiáját és az oldalakhoz való hozzárendelést írja le.

## Komponensfa (hierarchia)

- **App**
  - **MainLayout**
    - `NavMenu`
    - `HeaderUserMenu`
    - `Footer`
  - **DashboardPage**
    - `MeterSummaryCard`
    - `PendingReadingsCard`
    - `NotificationsWidget`
  - **MetersPage**
    - `MeterList` → `MeterCard`
    - `AddMeterDialog` / `EditMeterDialog`
    - `MeterDetailsPanel`
  - **ReadingPage**
    - `ReadingForm`
    - `ReadingPhotoUpload`
    - `ReadingValidationAlert`
  - **HistoryPage**
    - `ReadingHistoryTable` (szűrők: dátum, státusz)
    - `ReadingStatusBadge`
  - **InvoicesPage**
    - `InvoiceList`
    - `InvoiceDetailsModal` (letöltés/nyomtatás)
  - **NotificationsPage**
    - `NotificationList`
    - `NotificationItem`
  - **ProfilePage**
    - `ProfileForm`
    - `ChangePasswordForm`
    - `BillingAddressForm`
  - **AdminArea**
    - `AdminLayout`
    - `SubmissionReviewTable`
    - `SubmissionDecisionDialog` (jóváhagyás/elutasítás)
    - `UserOverviewTable`
    - `ReportsChart`
  - **AuthPages**
    - `LoginForm`
    - `RegisterForm`
    - `ResetPasswordForm`

## Oldalak és hozzárendelt komponensek

| Oldal / nézet | Fő komponensek | Leírás |
| --- | --- | --- |
| Dashboard | DashboardPage, MeterSummaryCard, PendingReadingsCard, NotificationsWidget | Gyors áttekintés a gázórákról, esedékes bejelentésekről és értesítésekről. |
| Gázóráim | MetersPage, MeterList, MeterCard, Add/EditMeterDialog, MeterDetailsPanel | Gázórák listázása, új óra felvétele, meglévő módosítása/archiválása. |
| Mérőállás bejelentés | ReadingPage, ReadingForm, ReadingPhotoUpload, ReadingValidationAlert | Új mérőállás rögzítése, fotó feltöltése, helyes érték validációja. |
| Előzmények | HistoryPage, ReadingHistoryTable, ReadingStatusBadge | Beküldött mérőállások időrendi listája, státusz- és dátumszűrőkkel. |
| Számlák | InvoicesPage, InvoiceList, InvoiceDetailsModal | Számlák listázása, részletek megtekintése, PDF letöltés. |
| Értesítések | NotificationsPage, NotificationList, NotificationItem | Rendszer- és státusz értesítések olvasása, megjelölés olvasottként. |
| Profil | ProfilePage, ProfileForm, ChangePasswordForm, BillingAddressForm | Személyes és számlázási adatok kezelése, jelszócsere. |
| Admin: Bejelentés-kezelés | AdminArea, SubmissionReviewTable, SubmissionDecisionDialog | Beküldött mérőállások átnézése, jóváhagyás vagy elutasítás indoklással. |
| Admin: Felhasználók | AdminArea, UserOverviewTable | Ügyfelek listája, kapcsolt órák száma, utolsó bejelentés dátuma. |
| Admin: Riportok | AdminArea, ReportsChart | Statisztikák és grafikonok a beküldésekről és elutasításokról. |
| Bejelentkezés / Regisztráció | AuthPages, LoginForm, RegisterForm, ResetPasswordForm | Publikus belépési és fiók-létrehozási nézetek. |
