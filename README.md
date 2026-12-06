# Hírolvasó App kiegészítése

Az elkezdett Hírolvasó MAUI alkalmazást kell kiegészíteni 3 új oldallal: Árfolyam, Időjárás, Névnap. Az adatokat a mellékelt publikus API végpontok segítségével lehet elérni. Az elkészült oldalak tükrözzék a mellékelt képernyőképeket, de egészítsék ki bátran grafikus elemekkel, hogy látványos eredmények készüljenek.

A feladat végrehajtásának javasolt sorrendje:
1.  `GenericAPIRepository` osztály kiegészítése az oldalakhoz tartozó enumokkal, URL-ekkel.
2.	Model osztály készítése a **Models** mappában, az API által kapott JSON adat alapján.
3.	Oldal (ContentPage - XAML) hozzáadása a **Views** mappához, menüpont készítése az *AppShell* fájlban.
4.	XAML oldal megtervezése példa adatokkal, adatkötés nélkül.
5.	ViewModel osztály készítése a **ViewModels** mappában, ami felhasználja a Model és a Repository objektumot.
6.	BindingContext hozzáadása XAML vagy függőségi injektálás segítségével (*MauiProgram.cs*)
7.	XAML oldal frissítése adatkötéssel a ViewModel tulajdonságaival.
8.	Tesztelés, kommentek készítése.

## Árfolyam

![Árfolyam](Képek/árfolyam.png)

API végpont (GET): https://infojegyzet.hu/webszerkesztes/php/valuta/api/v1/arfolyam/

Jelenítse meg az alkalmazásban a jelenlegi euró és dollár árfolyamot. A valutákat és a hozzájuk tartozó euró értékeket egy szótárban fogja megkapni az API-tól.

## Időjárás

![Időjárás](Képek/időjárás.png)

API végpont (GET): https://api.infojegyzet.hu/idojaras/

Jelenítse meg az alkalmazásban a jelenlegi időjárást az API segítségével. A kép / ikon megjelenítése hibát okozhat, így az elhagyható elem.

## Névnap

![Névnap](Képek/névnap.png)

API végpont (GET): https://www.nevinfo.hu/api/v1/ma

Jelenítse meg az alkalmazásban a jelenlegi névnapokat.

## Menüpontok

![Menü](Képek/menü.png)