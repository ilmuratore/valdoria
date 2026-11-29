<div align="center">

![Valdoria — Illustrazione originale di un RPG 2D top-down](assets/banner.svg)

# Valdoria

**Un RPG 2D top-down come laboratorio pratico di C#, Unity e programmazione orientata agli oggetti.**

![Unity](https://img.shields.io/badge/Unity-6.3_LTS-222222?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Game_Logic-7252A5)
![Status](https://img.shields.io/badge/Status-Educational_Project-A36C43)

[Portfolio case study](https://ilmuratore.github.io/portfolio/projects/valdoria/) · [GitHub profile](https://github.com/ilmuratore)

</div>

## Panoramica

**Valdoria** è un progetto videoludico 2D sviluppato con Unity e C#, utilizzato come caso studio nel percorso formativo di game development. Le meccaniche collegano concetti di OOP, composizione di componenti, gestione degli stati e progettazione di logiche riutilizzabili.

> [!NOTE]
> Il gioco è un **laboratorio didattico in evoluzione**, non un prodotto commerciale. Il banner è un'illustrazione concettuale, non una schermata acquisita dall'editor.

## Sistemi presenti nel progetto

| Sistema | Implementazione / area didattica |
| --- | --- |
| **Movimento e animazione** | Movimento top-down, input del giocatore, Animator e transizioni. |
| **Combattimento** | Attacchi, bersagli, danni, gestione della salute e morte dei personaggi. |
| **NPC / IA** | Pattugliamento, inseguimento, ricerca, attacco e rientro gestiti mediante stati. |
| **Personaggi / OOP** | Gerarchie condivise, classi derivate e interfacce di interazione. |
| **Progressione** | Esperienza, livelli e aggiornamento della UI. |
| **Missioni** | Classe astratta `Missione`, obiettivi specializzati e dialoghi NPC. |
| **Interfaccia** | Barra vita, pannelli e componenti TextMesh Pro. |
| **Mondo** | Mappe 2D, livelli e cambi di piano del personaggio. |

La disponibilità delle singole meccaniche nelle scene dipende dallo stato del progetto Unity e dai riferimenti configurati nell'Inspector.

## Stack tecnico

**Unity 6.3 LTS (6000.3.28f1)** · **C#** · **URP 2D** · **Unity Input System** · **Animator** · **TextMesh Pro**

## Architettura del gameplay

```text
Unity scenes / GameObjects
    │
    ├── Player
    │    ├── Input e Movimento
    │    ├── Statistiche, vita e attacco
    │    └── Esperienza / progressione
    │
    ├── NPC
    │    ├── Stati: pattuglia / ricerca / inseguimento / attacco
    │    ├── Nemici e alleati
    │    └── Interazioni e missioni
    │
    └── UI / Scene
         ├── HUD salute e progresso
         ├── Quest e dialoghi
         └── Mappe e livelli
```

Script principali sotto `Assets/Scripts/`, inclusi `Entity/`, `Giocatore/`, `NPC/`, `Quest/` e `Interfaces/`. Scene e risorse Unity sono versionate insieme ai file `.meta`.

## Avvio

1. Installa **Unity Hub** e l'editor **6000.3.28f1** (Unity 6.3 LTS).
2. Clona il repository:
   ```bash
   git clone https://github.com/ilmuratore/valdoria.git
   ```
3. Apri la cartella `valdoria` tramite Unity Hub.
4. Apri una scena da `Assets/Scenes/` e controlla che riferimenti, prefabs e Input Actions siano assegnati.
5. Premi **Play** nell'editor per provare la scena.

> [!IMPORTANT]
> Questo è un progetto Unity con asset e scene: non si avvia con `dotnet run`. Alcune scene possono dipendere da riferimenti impostati nell'editor; non viene dichiarata una build standalone distribuita o una suite automatica già verificata.

## Aspetti didattici

Valdoria permette di esercitarsi su incapsulamento, ereditarietà, polimorfismo, classi astratte, interfacce, eventi, componenti Unity e macchine a stati. Il repository include moduli e sistemi che possono essere ampliati durante le esercitazioni del corso.

## Autore

[Simone Iengo](https://github.com/ilmuratore) · [Portfolio](https://ilmuratore.github.io/portfolio/)
