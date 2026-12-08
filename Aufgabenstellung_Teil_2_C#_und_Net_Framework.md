# Aufgabenstellung Teil 2 – Bereich C# und .Net

*Schleupen – Bereich Energie- und Wasserwirtschaft*

## Anforderungen & Architektur

Erstellen Sie eine Applikation zur Verwaltung von Personendaten mit Anschriften und Telefonnummern.

- Nutzen Sie für die Datenhaltung ein relationales Datenbanksystem und die Datenbankstruktur, welche im Zuge der SQL-Aufgabe entstanden ist.
- Wählen Sie für die Erstellung der Benutzeroberfläche aus den für die .Net-Umgebung zur Verfügung stehenden Techniken eine Variante aus (z.B. WinForms, WPF, ASP.Net, Blazor, ...).
- Nutzen Sie für den Datenbankzugriff einen Objekt-Relationalen-Mapper (z.B. Entity Framework, nHibernate, ...).
- Implementieren Sie die Applikation in einer passenden Architektur (z.B. 3-schichtige Architektur, Clean Architektur, …).
- Nutzen Sie für die Bereitstellung der Applikationslogik Webservices auf Basis von REST und JSON.
- Erstellen Sie Beispiel-Tests für die Anwendung. Es ist keine 100% Testabdeckung erwartet.

## Funktionalität

Dem Anwender soll nach dem Start der Applikation eine leere Ergebnistabelle und eine Schaltfläche zum Laden von Personen zur Verfügung stehen. Das Betätigen der Schaltfläche soll die in der Datenbank befindlichen Personendatensätze über den Webservice laden und in der Ergebnistabelle anzeigen. Es soll die optionale Angabe eines Namens als Suchkriterium in einer TextBox an der Oberfläche möglich sein. Wenn ein Suchkriterium angegeben wurde, werden nur die Personendatensätze angezeigt, welche dem Kriterium entsprechen.

Wenn der Anwender eine Person auswählt, sollen in einem neuen Dialog-Fenster die Detaildaten, Anschriften und Telefonnummern angezeigt werden.

## Zusatzaufgabe

Der Anwender soll den Namen ändern und die Adressen und die Telefonnummern von Personendatensätzen an der Oberfläche hinzufügen bzw. entfernen können. Die Änderungen sollen an den Webservice geschickt und in der Datenbank gespeichert werden.

## Abgabe

Veröffentlichen Sie die Lösung der Aufgaben (Teil 1 und 2) möglichst in einem Repository und teilen Sie den Link dazu mit. Alternativ stellen Sie das Repository als .zip-Datei zur Verfügung.
