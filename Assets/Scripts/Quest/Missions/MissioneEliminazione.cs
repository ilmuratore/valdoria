using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.UI;

public abstract class MissioneEliminazione : Missione
{
    [Header("Nemici dellla missione")]
    [SerializeField] private GameObject prefabNemico;
    [SerializeField] private Transform[] puntiGenerazione;
    private readonly HashSet<ObiettivoNemicoMissione> nemiciAttivi = new HashSet<ObiettivoNemicoMissione>();
    public int Eliminati { get; private set; }
    public int Totale { get; private set; }
    protected abstract string NomeNemici { get; }
    public override string TestoObiettivo => $"{NomeNemici} eliminati : {Eliminati}/{Totale}";
    protected override bool VerificaPreparazione()
    {
        if (prefabNemico == null || !prefabNemico.activeSelf || prefabNemico.GetComponent<Nemico>() == null
            || prefabNemico.GetComponent<StatistichePersonaggio>() == null ||
            puntiGenerazione == null) return false;
        foreach(Transform punto in puntiGenerazione)
        {
            if (punto != null) return true;
        }
        return false;
    }

    protected override void AvviaObiettivi()
    {
        Eliminati = 0;
        Totale = 0;
        nemiciAttivi.Clear();
        for(int i = 0; i < puntiGenerazione.Length; i++)
        {
            Transform punto = puntiGenerazione[i];
            if (punto == null) continue;
            CreaNemico(i, punto.position, -1);
            Totale++;
        }
    }

    public void RegistraEliminazione(ObiettivoNemicoMissione nemico)
    {
        if (Stato != StatoMissione.InCorso || !nemiciAttivi.Remove(nemico)) return;
        Eliminati++;
        if (Eliminati == Totale)
        {
            ObiettiviCompletati();
        }
        else
        {
            NotificaModifica();
        }   
    }

    public override DatiMissione CreaDati()
    {
        DatiMissione dati = base.CreaDati();
        dati.totale = Totale;
        dati.eliminati = Eliminati;
        foreach(ObiettivoNemicoMissione nemico in nemiciAttivi)
        {
            if (nemico == null) continue;
            StatistichePersonaggio stats = nemico.GetComponent<StatistichePersonaggio>();
            if (stats == null || stats.VitaAttuale <= 0) continue;
            dati.nemici.Add(new DatiNemico
            {
                indiceSpawn = nemico.IndiceSpawn,
                posizione = nemico.transform.position,
                vitaAttuale = stats.VitaAttuale
            });
        }
        return dati;
    }

    public override void Ripristina(DatiMissione dati)
    {
        nemiciAttivi.Clear();
        Totale = dati.totale;
        Eliminati = dati.eliminati;
        if((StatoMissione)dati.stato == StatoMissione.InCorso && dati.nemici != null && prefabNemico != null)
        {
            foreach(DatiNemico nemico in dati.nemici)
            {
                if(nemico.vitaAttuale > 0)
                {
                    CreaNemico(nemico.indiceSpawn, nemico.posizione, nemico.vitaAttuale);
                }
            }
        }
        base.Ripristina(dati);
    }

    private void CreaNemico(int indice, Vector3 posizione, int vitaSalvata)
    {
        Quaternion rotazione = Quaternion.identity;
        if(puntiGenerazione != null && indice >= 0 && indice < puntiGenerazione.Length && puntiGenerazione[indice] != null)
        {
            rotazione = puntiGenerazione[indice].rotation;
        }
        GameObject nemico = Instantiate(prefabNemico, posizione, rotazione);
        RilevamentoNPC sensore = nemico.GetComponent<RilevamentoNPC>();
        if (sensore != null) sensore.ImpostaBersaglio(giocatore);
        ObiettivoNemicoMissione obiettivo = nemico.GetComponent<ObiettivoNemicoMissione>();
        if (obiettivo == null) obiettivo = nemico.AddComponent<ObiettivoNemicoMissione>();
        obiettivo.Inizializza(this, indice);
        nemiciAttivi.Add(obiettivo);
        if(vitaSalvata > 0)
        {
            StatistichePersonaggio stats = nemico.GetComponent<StatistichePersonaggio>();
            stats.RipristinaValore(stats.VitaMassima, stats.VitaAttuale, stats.Forza, stats.Difesa);
        }
    }
}
