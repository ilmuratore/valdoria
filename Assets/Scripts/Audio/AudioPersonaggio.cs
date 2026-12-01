using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor.Media;
using UnityEngine;

[RequireComponent(typeof(StatistichePersonaggio))]
public class AudioPersonaggio : MonoBehaviour
{
    [Header("Sorgenti audio")]
    [SerializeField] private AudioSource sorgentePassi;
    [SerializeField] private AudioSource sorgenteEffetti;

    [Header("Clip")]
    [SerializeField] private AudioClip[] passi;
    [SerializeField] private AudioClip attacco;
    [SerializeField] private AudioClip danno;
    [SerializeField] private AudioClip morte;

    [Header("Impostazioni Passi")]
    [SerializeField] private float intervalloMinimoPassi = 0.4f;

    private StatistichePersonaggio statistiche;
    private int vitaPrecedente;
    private float tempoUltimoPasso = -10f;


    private void Awake()
    {
        statistiche = GetComponent<StatistichePersonaggio>();
        vitaPrecedente = statistiche.VitaAttuale;
    }

    private void Start()
    {
        vitaPrecedente = statistiche.VitaAttuale;
    }

    private void OnEnable()
    {
        vitaPrecedente = statistiche.VitaAttuale;
        statistiche.ValoriModificati += VitaModificata;
    }

    private void OnDisable()
    {
        statistiche.ValoriModificati -= VitaModificata;
    }
    public void SuonaPasso()
    {
        if (Time.timeScale == 0f || sorgentePassi == null || passi == null || passi.Length == 0)
        {
            return;
        }
        if (Time.time - tempoUltimoPasso < intervalloMinimoPassi) return;
        tempoUltimoPasso = Time.time;
        AudioClip clip = passi[Random.Range(0, passi.Length)];
        if (clip != null) sorgentePassi.PlayOneShot(clip);
    }

    public void SuonaAttacco()
    {
        if (Time.timeScale == 0f || sorgenteEffetti == null || attacco == null) return;
        sorgenteEffetti.PlayOneShot(attacco);
    }

    private void VitaModificata()
    {
        int vita = statistiche.VitaAttuale;
        bool haPersoVita = vita < vitaPrecedente;
        vitaPrecedente = vita;
        if (!haPersoVita || sorgenteEffetti == null) return;
        AudioClip clip = vita == 0 ? morte : danno;
        if (clip != null) sorgenteEffetti.PlayOneShot(clip);
    }

}
