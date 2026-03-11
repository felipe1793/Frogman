using UnityEngine;
using UnityEngine.UIElements;

public class caixaGeral : MonoBehaviour
{
    private GroupBox pergunta;

    public string resposta;
    public string questão;

    public string alternativaAText;
    public string alternativaBText;
    public string alternativaCText;
    public string alternativaDText;

    public Button alternativaA;
    public Button alternativaB;
    public Button alternativaC;
    public Button alternativaD;

    public UIDocument uiDocument;
    public UIDocument feedBack;

    private Label lblPositivo;
    private Label lblNegativo;
    private Label lblTitulo;
    private Label lblFim;

    private System.Action acaoA, acaoB, acaoC, acaoD;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pergunta = uiDocument.rootVisualElement.Q<GroupBox>("questao");
        pergunta.style.display = DisplayStyle.None;

        // Label "Parabens"
        lblPositivo = feedBack.rootVisualElement.Q<Label>("fdPositivo");
        lblPositivo.style.display = DisplayStyle.None;
        
        // Label "Erro"
        lblNegativo = feedBack.rootVisualElement.Q<Label>("fdNegativo");
        lblNegativo.style.display = DisplayStyle.None;
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log(gameObject.name);
        Destroy(gameObject);
        pergunta.style.display = DisplayStyle.Flex;
        montarQuestao();
        pausa(true);
    }

    public void exibeLblPositivo() {
        var root = uiDocument.rootVisualElement;
        lblPositivo.style.display = DisplayStyle.Flex;
        limpaEventosClick();

        // Agenda uma execução para daqui a 2000 milissegundos (2 segundos)
        root.schedule.Execute(() => {
            lblPositivo.style.display = DisplayStyle.None; // Exemplo: esconder o feedback
        }).StartingIn(2000);
    }

    public void exibeLblNegativo() {
        var root = uiDocument.rootVisualElement;
        lblNegativo.style.display = DisplayStyle.Flex;
        limpaEventosClick();

        // Agenda uma execução para daqui a 2000 milissegundos (2 segundos)
        root.schedule.Execute(() => {
            lblNegativo.style.display = DisplayStyle.None; // Exemplo: esconder o feedback
        }).StartingIn(2000);
    }

    public void responderPerguntas(string resposta, string alternativa) {
        if (resposta == alternativa) {
            pergunta.style.display = DisplayStyle.None;
            exibeLblPositivo();
            pausa(false);
        } else {
            pergunta.style.display = DisplayStyle.None;
            exibeLblNegativo();
            pausa(false);
            }
    }

    public void pausa(bool value) {
        if(value) {
            Time.timeScale = 0f; //Pausa o jogo
        } else {
            Time.timeScale = 1f; //Tira do pause
        }
    }

    public void montarQuestao() {
        
        // Gerando o registro do evento de clique
        acaoA = () => responderPerguntas(resposta, alternativaA.text);
        acaoB = () => responderPerguntas(resposta, alternativaB.text);
        acaoC = () => responderPerguntas(resposta, alternativaC.text);
        acaoD = () => responderPerguntas(resposta, alternativaD.text);

        alternativaA = uiDocument.rootVisualElement.Q<Button>("Resposta1");
        alternativaA.text = alternativaAText;
        alternativaA.clicked += acaoA;

        

        alternativaB = uiDocument.rootVisualElement.Q<Button>("Resposta2");
        alternativaB.text = alternativaBText;
        alternativaB.clicked += acaoB;

        alternativaC = uiDocument.rootVisualElement.Q<Button>("Resposta3");
        alternativaC.text = alternativaCText;
        alternativaC.clicked += acaoC;

        alternativaD = uiDocument.rootVisualElement.Q<Button>("Resposta4");
        alternativaD.text = alternativaDText;
        alternativaD.clicked += acaoD;

        lblTitulo = uiDocument.rootVisualElement.Q<Label>("Titulo");
        lblTitulo.text = questão;
    }

    public void limpaEventosClick()
    {
        alternativaA.clicked -= acaoA;
        alternativaB.clicked -= acaoB;
        alternativaC.clicked -= acaoC;
        alternativaD.clicked -= acaoD;
    }
}
