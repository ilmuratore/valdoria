<div align="center">

![Valdoria — illustrazione editoriale del progetto](assets/portfolio-cover.svg)

# Valdoria

**RPG 2D top-down in Unity: un laboratorio di gameplay, C# e progettazione orientata agli oggetti.**

![Unity](https://img.shields.io/badge/Unity-6.3_LTS-34312E?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-Gameplay-7A4C84?logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Stato-In_sviluppo-B37955)

[**Case study nel portfolio**](https://ilmuratore.github.io/portfolio/projects/valdoria/) · [**Codice**](Assets/Scripts) · [**Scene**](Assets/Scenes)

</div>

## Panoramica

Valdoria è un progetto didattico sviluppato durante un percorso di **game development con C# e Unity**. Ogni sistema di gioco traduce un argomento di programmazione in un componente verificabile nell'editor: classi e interfacce, ereditarietà, polimorfismo, gestione dello stato e interazione fra oggetti.

Il progetto è **in evoluzione**: non è presentato come videogioco pubblicato né come prodotto pronto per il rilascio.

> [!NOTE]
> La copertina è un'illustrazione concettuale. Non rappresenta uno screenshot del gameplay.

## Funzionalità

| Sistema | Implementazione nel repository |
| --- | --- |
| **Giocatore** | Movimento con Input System, animazioni, attacco, bersagli e danni |
| **Personaggi** | Classe base `Personaggio`, specializzazioni per giocatore, nemici e alleati |
| **NPC e IA** | Stati di pattugliamento, movimento casuale, inseguimento, ricerca e attacco |
| **Combattimento** | Gestione dell'attacco e della vita, morte del personaggio e ricompense |
| **Progressione** | Esperienza del giocatore, statistiche e interfaccia di progressione |
| **Missioni** | Gestore delle missioni, obiettivi, interazione con NPC e missioni specializzate |
| **Mappa** | Passaggi fra piani, minimappa che segue il giocatore e regolazione dello zoom |
| **Interfaccia** | Barra della vita, progressione e pannelli delle missioni |

## Stack tecnico

**Unity 6.3 LTS** (`6000.3.28f1`) · **C#** · **URP 2D** · **Unity Input System** · **TextMesh Pro**

## Architettura

I sistemi principali sono organizzati per responsabilità, usando componenti Unity e principi OOP:

```text
Assets/
├── Scenes/                  # Scene del progetto
├── Scripts/
│   ├── Entity/              # Personaggio, Giocatore, NPC, Nemico, Alleato
│   ├── Giocatore/           # Movimento, attacco, esperienza
│   ├── Interfaces/          # Contratti per bersagli, cura, danno e stati
│   ├── NPC/                 # Cervello, rilevamento, movimento e stati IA
│   ├── Quest/               # Missioni, interazioni e obiettivi
│   ├── UI/                  # Salute, progressione, missioni
│   └── Utiility/            # Attacco, minimappa e zoom
└── Settings/                # Input Actions e render pipeline
```

La struttura separa le responsabilità dei personaggi dagli stati della IA, dalle missioni e dalla UI. Il codice può essere studiato indipendentemente, ma le interazioni tra componenti richiedono la configurazione della scena Unity.

## Avvio rapido

1. Installa **Unity Hub** e la versione dell'editor specificata in `ProjectSettings/ProjectVersion.txt`.
2. Clona il repository:

   ```bash
   git clone https://github.com/ilmuratore/valdoria.git
   ```

3. Apri la cartella `valdoria` come progetto in Unity Hub.
4. Apri una scena in `Assets/Scenes/` (per esempio `Scena#1.unity`) e premi **Play**.

La prima importazione può richiedere la risoluzione dei package descritti in `Packages/manifest.json`.

## Ambito e limiti

- Questo repository è un **caso studio formativo**, con sistemi aggiunti progressivamente.
- La presenza di uno script non implica che ogni scena contenga già tutti gli oggetti e i riferimenti configurati.
- Non sono dichiarati una build distribuibile, un rilascio commerciale o una suite automatica di test del gameplay.
- Per verificare una modifica usa una scena di test, la Console di Unity e prove in Play Mode.

## Autore

[Simone Iengo](https://github.com/ilmuratore) · [Portfolio](https://ilmuratore.github.io/portfolio/)
