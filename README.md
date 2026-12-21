# Calendrier de l'Avent

Faites une copie du dépôt et clonez votre copie.

## Sites autorisés pendant l'examen

- [Classroom](https://classroom.google.com/)
- [GitHub](https://github.com)
- [Notes de cours 420-3P3](https://projets420.gitbook.io/asp.net/420-3p3-dev.-applications-windows)
- [Microsoft Learn](https://learn.microsoft.com/fr-ca/)
  - [WinUI 3](https://learn.microsoft.com/fr-ca/windows/apps/winui/winui3/)
  - [Entity Framework Core](https://learn.microsoft.com/fr-ca/ef/core/)
  - [C#](https://learn.microsoft.com/fr-ca/dotnet/csharp/)


## Liens utiles

- [Propriétés de DateTime (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/api/system.datetime?view=net-11.0#properties)

## Diagramme entité-relation

```mermaid
erDiagram
    EQUIPE |o--o{ PARTICIPANT : "regroupe"
    PARTICIPANT }o--o{ CASE : "ouvrir"

    EQUIPE {
        int Id PK
        string Nom
    }

    PARTICIPANT {
        int Id PK
        string Prenom
        string Nom
    }

    CASE {
        int Id PK
        int Jour
        string Titre
        string Description
        TypeSurprise Type
        int Points
    }

```

