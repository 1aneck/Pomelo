Project PomeloAgile

Project Management SystemPomelo je webová aplikace typu MVP (Minimum Viable Product) určená pro agilní správu projektů, sledování úkolů (Wedges) a management týmu. 
Aplikace byla navržena s důrazem na čistou architekturu, bezpečnost a uživatelskou přívětivost. 

Klíčové FunkceHierarchie uživatelů: 
Implementace rolí Project Manager (PM) a Member s rozdílnými úrovněmi oprávnění.

Správa projektů: 
Zakládání projektů, správa jejich životního cyklu a detailní přehled o postupu.

Dynamic Team Management: 
Unikátní systém přiřazování členů k projektům pomocí Many-to-Many relací.

Task Tracking (Wedges): 
Tvorba úkolů s prioritami, termíny a automatickou validací dat.

Security: 
Claims-based autorizace a bezpečné ukládání hesel pomocí ASP.NET Core Identity.

Použité Technologie
Backend: .NET 8, C#, ASP.NET Core 
Databáze: MS SQL Server, EF Core
Identita: ASP.NET Core Identity, Claims-based Authorization
Frontend: Razor Views
API: REST API, Swagger
Deployment: Azure App Service

Architektura
1. Service Layer Pattern
Aplikace striktně odděluje prezentační logiku od té byznysové. Kontrolery komunikují výhradně přes rozhraní (Interfaces) se servisní vrstvou, což zajišťuje vysokou testovatelnost a snadnou údržbu.
2. Data Transfer Objects (DTOs)
Pro přenos dat mezi vrstvami jsou využívána DTO. Tím je zabráněno nechtěnému úniku citlivých dat z doménových entit a je umožněna specifická validace pro každý formulář.
3. Entity Framework Core Relace
1:N (Pomelo -> Wedge): Klasická vazba projekt-úkol s kaskádovým mazáním.
M:N (Pomelo -> Picker): Implicitní vazba mezi členy a projekty umožňující flexibilní složení týmů.

Řešené Technické Výzvy
Hybridní Identity Model: 
Výzva spočívala v integraci standardního Identity systému s vlastní doménovou entitou Picker. Řešením bylo použití Custom Claims, které nesou informaci o ProjectRole napříč celou aplikací.
Cookie Authentication Conflict: 
Vyřešení konfliktu mezi vestavěným Identity schématem a manuální konfigurací cookies pro zajištění perzistentního přihlášení.

Jak aplikaci spustit:
Naklonujte repozitář.
Aktualizujte Connection String v appsettings.json.
V Package Manager Console spusťte: Update-Database
Spusťte aplikaci (F5).
První uživatel se musí zaregistrovat jako PM (přes seed nebo ruční úpravu v DB) pro přístup k administrativním funkcím.
