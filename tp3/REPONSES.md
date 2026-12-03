# TP 3 · Réponses

Binôme : Claude TSIANGANA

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

4. Participants :

| Participant | Classe(s) |
|---|---|
| Command | `ICommande` |
| ConcreteCommand | `AjouterOption`, `RetirerOption`, `ChangerCouleur`, `MacroCommande` |
| Invoker | `Historique` |
| Receiver | `Configuration` |

5. Pour annuler, une commande doit pouvoir revenir à l'état d'avant. `AjouterOption` n'a besoin de rien mémoriser : l'inverse d'« ajouter GPS » est « retirer GPS », et ses paramètres de construction suffisent. En revanche, `ChangerCouleur` écrase l'ancienne couleur et `RetirerOption` perd la position de l'option. Ces informations n'existent plus après `Executer`. Chaque commande doit donc les **capturer dans un champ au moment de l'exécution** (`_ancienneCouleur`, `_position`) pour que `Annuler` puisse remettre la couleur d'avant ou réinsérer l'option à la même place.

6. `MacroCommande` combine **Command** et **Composite** : c'est une `ICommande` composée d'autres `ICommande`, que l'`Historique` traite exactement comme une commande simple, d'où un seul Ctrl+Z pour tout le pack. L'annulation se fait dans l'ordre inverse parce que chaque commande a été exécutée sur l'état laissé par la précédente et a mémorisé cet état-là. Il faut donc défaire comme une pile, en commençant par la plus récente. Exemple : rouge puis noir. Annuler « noir » remet rouge, puis annuler « rouge » remet blanc. Dans l'ordre direct, annuler « rouge » remettrait blanc, puis annuler « noir » remettrait rouge, ce qui est faux.

## Partie C · Chain of Responsibility

7. - **Ouvert/fermé et responsabilité unique** : chaque règle vit dans sa propre classe, testable seule (voir `ControleEspion`). Pour ajouter une règle, on écrit un nouveau maillon sans toucher aux contrôles existants, alors qu'avec trois `if` il faudrait modifier la méthode `Verifier` à chaque fois.
   - **Chaîne configurable** : l'ordre et la composition se décident à l'assemblage (`a.Puis(b).Puis(c)`) et non dans le code des règles. On peut donc construire plusieurs chaînes, par exemple une chaîne standard et une chaîne « flottes », réordonner les maillons ou en retirer un, sans modifier aucune classe. L'émetteur de la demande ne connaît que le premier maillon.

8. On crée une nouvelle classe `ControleSolvabilite : Controle` qui implémente `MotifDeRefus`. Ensuite, on modifie seulement l'assemblage dans `ChaineDeControles.Standard` pour la placer en tête : `solvabilite.Puis(stock).Puis(acompte).Puis(remise)`, puis on renvoie `solvabilite` comme premier maillon. Aucun contrôle existant ni la classe `Controle` ne changent.

9. Les deux enchaînent des objets, mais avec des intentions opposées :
   - `MacroCommande` (Composite + Command) **exécute toutes** ses commandes pour former une seule action, avec un « tout ou rien ». Chaque élément agit et modifie l'état.
   - La chaîne de `Controle` cherche **le premier** maillon qui prend en charge la demande, ici celui qui la refuse, et **s'arrête** dès qu'il l'a trouvé. Les maillons ne modifient rien : ils décident. L'intention est de découpler l'émetteur de celui qui traitera la demande, pas d'agréger des actions.

## Bonus · Memento

10. - **Mémoriser une seule valeur** (comme `ChangerCouleur`, approche Command « classique ») quand l'action ne touche qu'une petite partie de l'état et qu'on sait calculer son inverse à partir de peu d'informations. C'est léger en mémoire, ce qui compte avec un long historique, et précis : seule la partie modifiée est restaurée.
    - **Mémoriser tout l'état** (Memento, comme `Reinitialiser`) quand l'inverse ne se calcule pas, parce que l'action efface beaucoup d'informations d'un coup (couleur, toutes les options et leur ordre), ou quand l'état est trop complexe pour reconstruire l'inverse à la main. C'est plus coûteux en mémoire, mais simple et sûr. Le memento reste opaque (`IInstantane`, type privé imbriqué), donc l'encapsulation de `Configuration` est préservée : la commande garde la sauvegarde sans pouvoir la lire.
