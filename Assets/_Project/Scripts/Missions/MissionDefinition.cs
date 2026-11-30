using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [CreateAssetMenu(menuName = "Aqui No Paso Nada/Misión")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [SerializeField] private string identifier;
        [SerializeField] private string title;
        [SerializeField] private string client;
        [SerializeField, TextArea] private string description;
        [SerializeField] private string scenePath;
        [SerializeField, Min(0)] private int theoreticalPayment = 350;
        [SerializeField] private Vector3 categoryWeights = new Vector3(0.4f, 0.4f, 0.2f);
        [SerializeField] private bool tutorialEnabled = true;
        [SerializeField, TextArea] private string introduction;
        [SerializeField, TextArea] private string midpointMessage;
        [SerializeField, TextArea] private string completionMessage;
        public string Identifier => identifier;
        public string Title => title;
        public string Client => client;
        public string Description => description;
        public string ScenePath => scenePath;
        public int TheoreticalPayment => theoreticalPayment;
        public Vector3 CategoryWeights => categoryWeights;
        public bool TutorialEnabled => tutorialEnabled;
        public string Introduction => introduction;
        public string MidpointMessage => midpointMessage;
        public string CompletionMessage => completionMessage;

        public void Configure(string id, string missionTitle, string clientName, string summary, string path,
            string intro, string midpoint, string ending)
        {
            identifier = id;
            title = missionTitle;
            client = clientName;
            description = summary;
            scenePath = path;
            introduction = intro;
            midpointMessage = midpoint;
            completionMessage = ending;
        }
    }
}
