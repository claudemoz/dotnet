# TP 3 · Réponses

Binôme :

## Partie A · Observer

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Commande {
    -List~IObservateurCommande~ _observateurs
    +string Numero
    +string EmailClient
    +Statut Statut
    +event StatutModifie
    +Abonner(IObservateurCommande)
    +Desabonner(IObservateurCommande)
    +ChangerStatut(Statut)
  }
  class IObservateurCommande {
    <<interface>>
    +StatutModifie(Commande, Statut ancien, Statut nouveau)
  }
  class AvisClient
  class JournalDeSuivi {
    +List~string~ Lignes
  }
  class EnqueteSatisfaction
  class IMessagerie {
    <<interface>>
    +Envoyer(string, string)
  }
  Commande o--> "*" IObservateurCommande : notifie
  IObservateurCommande <|.. AvisClient
  IObservateurCommande <|.. JournalDeSuivi
  IObservateurCommande <|.. EnqueteSatisfaction
  AvisClient --> IMessagerie
  EnqueteSatisfaction --> IMessagerie
  EnqueteSatisfaction ..> Commande : se désabonne
```

| Participant | Classe(s) |
|---|---|
| Subject | `Commande` |
| Observer | `IObservateurCommande` |
| ConcreteObserver | `AvisClient`, `JournalDeSuivi`, `EnqueteSatisfaction` |

2. `EnqueteSatisfaction` appelle `Desabonner(this)` **pendant** que `ChangerStatut` parcourt la liste des observateurs avec `foreach`. Retirer un élément d'une `List<T>` en cours d'énumération lève une `InvalidOperationException` (« Collection was modified »). Sans exception, on risquerait aussi de sauter l'observateur suivant (le journal, abonné après l'enquête). Pour l'éviter, `ChangerStatut` parcourt une **copie** de la liste (`_observateurs.ToList()`) : le désabonnement modifie la vraie liste, sans toucher la copie énumérée, et tous les abonnés présents au début de la notification sont prévenus.

3. - **Interface `IObservateurCommande`** : le contrat est explicite et nommé. Un observateur est une vraie classe qui peut avoir un état et des dépendances (`IMessagerie`, `Lignes`), être testée seule et se désabonner facilement avec `this`. Le sujet contrôle aussi la gestion des abonnés, par exemple en refusant un double abonnement.
   - **Événement `StatutModifie`** : c'est le mécanisme natif de C#. Une simple lambda peut s'abonner avec `+=` sans créer de classe, ce qui le rend léger pour un besoin ponctuel. Le sujet ne déclare aucune interface : seul le délégué `EventHandler<StatutModifieArgs>` sert de contrat.

## Partie B · Command

4.

| Participant | Classe(s) |
|---|---|
| Command | |
| ConcreteCommand | |
| Invoker | |
| Receiver | |

5.

6.

## Partie C · Chain of Responsibility

7.

8.

9.

## Bonus · Memento

10.
