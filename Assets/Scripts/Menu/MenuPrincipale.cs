using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipale : MonoBehaviour
{
    [Header("Pannelli")]
    [SerializeField] private GameObject pannelloPricipale;
    [SerializeField] private GameObject pannelloImpostazioni;
    [SerializeField] private GameObject pannelloCaricamento;

    [Header("Continua")]
    [SerializeField] private Button pulsanteContinua;

    [Header("Scena")]
    [SerializeField] private string nomeScenaGioco = "Scena_Test";

    [Header("Audio")]
    [SerializeField] private AudioSource sorgenteEffetti;
    [SerializeField] private AudioClip suonoClick;

    private bool caricamentoInCorso;

    private void Start()
    {
        pannelloPricipale.SetActive(true);
        pannelloCaricamento.SetActive(false);
        pannelloImpostazioni.SetActive(false);
        pulsanteContinua.gameObject.SetActive(ArchivioSalvataggi.Esiste);

    }

    public void ApriImpostazioni()
    {
        SuonaClick();
        pannelloPricipale.SetActive(false);
        pannelloImpostazioni.SetActive(true);
    }

    public void ChiudiImpostazioni()
    {
        SuonaClick();
        GestoreImpostazioni.Istanza?.Salva();
        pannelloImpostazioni.SetActive(false);
        pannelloPricipale.SetActive(true);
    }
    public void Continua()
    {
        if (caricamentoInCorso) return;
        if (!ArchivioSalvataggi.PreparaCaricamento())
        {
            Debug.LogWarning("Nessuna partita valida da caricare.");
            return;
        }
        SuonaClick();
        GestoreImpostazioni.Istanza?.Salva();
        StartCoroutine(CaricaGioco());

    }
    public void NuovaPartita()
    {
        if (caricamentoInCorso) return;
        SuonaClick();
        GestoreImpostazioni.Istanza?.Salva();
        ArchivioSalvataggi.NuovaPartita();
        StartCoroutine(CaricaGioco());
    }

    private IEnumerator CaricaGioco()
    {
        caricamentoInCorso = true;
        pannelloPricipale.SetActive(false);
        pannelloImpostazioni.SetActive(false);
        pannelloCaricamento.SetActive(true);

        yield return new WaitForSecondsRealtime(5f);
        AsyncOperation operazione = SceneManager.LoadSceneAsync(nomeScenaGioco, LoadSceneMode.Single);
        while (!operazione.isDone)
        {
            yield return null;
        }
    }

    public void Esci()
    {
        if (caricamentoInCorso) return;
        SuonaClick();
        GestoreImpostazioni.Istanza?.Salva();
        StartCoroutine(ChiudiGioco());
    }

    private IEnumerator ChiudiGioco()
    {
        yield return new WaitForSecondsRealtime(3f);
        Application.Quit();
    }

    private void SuonaClick()
    {
        if(sorgenteEffetti != null && suonoClick != null)
        {
            sorgenteEffetti.PlayOneShot(suonoClick);
        }
    }
}
