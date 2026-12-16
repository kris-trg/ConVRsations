using UnityEngine;

// ============================================================================
//  HeadLookAt
// ----------------------------------------------------------------------------
//  Dreht den Kopf des NPC in Richtung der Spielerkamera, damit Blickkontakt
//  entsteht. Ohne das schaut die Figur starr geradeaus oder - je nach
//  Animation - sogar an der Versuchsperson vorbei.
//
//  Wie es funktioniert:
//  Unity bietet für humanoide Rigs die Methode SetLookAtPosition an. Sie
//  mischt die Blickrichtung über die laufende Animation, ohne sie zu ersetzen.
//  Der Aufruf muss zwingend in OnAnimatorIK stattfinden - das ist der Moment
//  im Bildaufbau, in dem Unity die inverse Kinematik berechnet.
//
//  Voraussetzungen:
//    1. Der Animator braucht einen HUMANOIDEN Avatar (nicht Generic).
//       Zu prüfen beim FBX-Import: Rig -> Animation Type -> Humanoid
//    2. Im Animator Controller muss beim Layer (Zahnrad-Symbol oben rechts
//       in der Layer-Liste) das Häkchen "IK Pass" gesetzt sein.
//       Ohne IK Pass wird OnAnimatorIK nie aufgerufen.
//
//  Einbau:
//    Dieses Skript an das GameObject mit der Animator-Komponente hängen
//    (also an den NPC selbst, nicht an den AICharacter).
// ============================================================================
[RequireComponent(typeof(Animator))]
public class HeadLookAt : MonoBehaviour
{
    [Header("Ziel")]
    [Tooltip("Worauf die Figur schauen soll. Leer lassen, dann wird " +
             "automatisch die Hauptkamera verwendet (in VR also der Kopf " +
             "der Versuchsperson).")]
    [SerializeField] private Transform zielTransform;

    [Header("Stärke")]
    [Tooltip("Wie stark der Blick insgesamt dem Ziel folgt. " +
             "0 = gar nicht, 1 = vollständig.")]
    [Range(0f, 1f)]
    [SerializeField] private float gesamtGewicht = 0.8f;

    [Tooltip("Anteil der Körperdrehung. Höhere Werte lassen den Oberkörper " +
             "mitgehen - wirkt natürlicher, kann aber bei sitzenden Figuren " +
             "komisch aussehen.")]
    [Range(0f, 1f)]
    [SerializeField] private float koerperGewicht = 0.15f;

    [Tooltip("Anteil der Kopfdrehung. Das ist der Hauptanteil.")]
    [Range(0f, 1f)]
    [SerializeField] private float kopfGewicht = 0.7f;

    [Tooltip("Anteil der Augenbewegung. Wirkt nur, wenn das Modell Augen " +
             "als eigene Knochen im Rig hat.")]
    [Range(0f, 1f)]
    [SerializeField] private float augenGewicht = 0.5f;

    [Tooltip("Begrenzt, wie weit der Blick vom Ruhezustand abweichen darf. " +
             "0 = keine Begrenzung, 1 = starke Begrenzung.")]
    [Range(0f, 1f)]
    [SerializeField] private float begrenzung = 0.5f;

    [Header("Verhalten")]
    [Tooltip("Maximaler Winkel in Grad, bis zu dem die Figur dem Ziel folgt. " +
             "Steht die Person weiter seitlich, schaut die Figur geradeaus " +
             "statt sich zu verrenken.")]
    [SerializeField] private float maxWinkel = 75f;

    [Tooltip("Wie schnell der Blick dem Ziel folgt. Kleinere Werte wirken " +
             "ruhiger, größere aufmerksamer.")]
    [SerializeField] private float folgeGeschwindigkeit = 3f;

    [Header("Nur beim Sprechen (optional)")]
    [Tooltip("Wenn gesetzt, schaut die Figur nur während des Sprechens zur " +
             "Kamera. Leer lassen für dauerhaften Blickkontakt.")]
    [SerializeField] private AIConversationManager conversationManager;

    [Tooltip("Blickstärke, wenn gerade NICHT gesprochen wird. Ein kleiner " +
             "Wert wirkt aufmerksam, ohne zu starren.")]
    [Range(0f, 1f)]
    [SerializeField] private float gewichtBeimZuhoeren = 0.5f;

    private Animator animator;

    // Das aktuell verwendete Gewicht. Wird weich an den Zielwert angeglichen,
    // damit der Kopf nicht ruckartig umspringt.
    private float aktuellesGewicht = 0f;

    // Die Position, auf die aktuell geschaut wird. Wird ebenfalls weich
    // nachgeführt, sonst zuckt der Blick bei jeder Kopfbewegung der
    // Versuchsperson mit.
    private Vector3 aktuellesZiel;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        // Wenn kein Ziel gesetzt ist, die Hauptkamera verwenden.
        // In VR ist das die Kamera im XR Origin, also der Kopf des Spielers.
        if (zielTransform == null)
        {
            Camera kamera = Camera.main;
            if (kamera != null)
            {
                zielTransform = kamera.transform;
            }
            else
            {
                Debug.LogWarning("[HeadLookAt] Keine Hauptkamera gefunden. " +
                                 "Hat die Kamera das Tag 'MainCamera'? " +
                                 "Alternativ im Inspector ein Ziel zuweisen.");
            }
        }

        if (zielTransform != null)
            aktuellesZiel = zielTransform.position;
    }

    // ------------------------------------------------------------------------
    //  OnAnimatorIK wird von Unity einmal pro Bild aufgerufen - aber nur,
    //  wenn im Animator Controller beim Layer "IK Pass" aktiviert ist.
    //  Kommt diese Methode nie zum Zug, ist das die erste Stelle zum Prüfen.
    // ------------------------------------------------------------------------
    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || zielTransform == null) return;

        // --- Zielgewicht bestimmen ---
        // Grundsätzlich schaut die Figur zur Kamera. Wenn ein
        // ConversationManager zugewiesen ist, wird der Blick beim Sprechen
        // intensiver als beim Zuhören.
        float zielGewicht;

        if (conversationManager != null && !conversationManager.IsSpeaking)
            zielGewicht = gewichtBeimZuhoeren;
        else
            zielGewicht = gesamtGewicht;

        // --- Winkel prüfen ---
        // Steht die Person zu weit seitlich oder hinter der Figur, soll sie
        // sich nicht verdrehen. Dann wird der Blick ausgeblendet.
        Vector3 richtung = zielTransform.position - transform.position;
        float winkel = Vector3.Angle(transform.forward, richtung);

        if (winkel > maxWinkel)
            zielGewicht = 0f;

        // --- Weich angleichen ---
        // Ohne diese Glättung würde der Kopf ruckartig umspringen, sobald
        // die Versuchsperson die Winkelgrenze über- oder unterschreitet.
        aktuellesGewicht = Mathf.Lerp(aktuellesGewicht, zielGewicht,
                                      Time.deltaTime * folgeGeschwindigkeit);

        aktuellesZiel = Vector3.Lerp(aktuellesZiel, zielTransform.position,
                                     Time.deltaTime * folgeGeschwindigkeit);

        // --- An den Animator übergeben ---
        // SetLookAtWeight(gesamt, körper, kopf, augen, begrenzung)
        animator.SetLookAtWeight(
            aktuellesGewicht,
            koerperGewicht,
            kopfGewicht,
            augenGewicht,
            begrenzung);

        animator.SetLookAtPosition(aktuellesZiel);
    }

    // ------------------------------------------------------------------------
    //  Setzt das Blickziel zur Laufzeit. Wird gebraucht, wenn der Avatar erst
    //  während des Spiels erzeugt wird oder die Kamera wechselt.
    // ------------------------------------------------------------------------
    public void SetZiel(Transform neuesZiel)
    {
        zielTransform = neuesZiel;
        if (neuesZiel != null)
            aktuellesZiel = neuesZiel.position;
    }
}