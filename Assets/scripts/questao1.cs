using UnityEngine;
using UnityEngine.UIElements;

public class questao1 : MonoBehaviour
{

    public UIDocument uiDocument;
    public UIDocument feedBack;
    private GroupBox pergunta;
    private Button alternativaA;
    private Button alternativaB;
    private Button alternativaC;
    private Button alternativaD;

    private Label lblPositivo;
    private Label lblNegativo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pergunta = uiDocument.rootVisualElement.Q<GroupBox>("questao1");

        // Label "Parabens"
        lblPositivo = feedBack.rootVisualElement.Q<Label>("fdPositivo");
        lblPositivo.style.display = DisplayStyle.None;
        
        // Label "Erro"
        lblNegativo = feedBack.rootVisualElement.Q<Label>("fdNegativo");
        lblNegativo.style.display = DisplayStyle.None;

        alternativaA = uiDocument.rootVisualElement.Q<Button>("Resposta1");
        alternativaA.clicked += Alternativa1;
        

        alternativaB = uiDocument.rootVisualElement.Q<Button>("Resposta2");
        alternativaB.clicked += Alternativa2;

        alternativaC = uiDocument.rootVisualElement.Q<Button>("Resposta3");
        alternativaC.clicked += Alternativa3;

        alternativaD = uiDocument.rootVisualElement.Q<Button>("Resposta4");
        alternativaD.clicked += Alternativa4;

        

        pergunta.style.display = DisplayStyle.None;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnCollisionEnter2D(Collision2D collision) {
        Destroy(gameObject);
        pergunta.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
    }

    public void Alternativa1() {
        Time.timeScale = 1f; //tira do pause
        pergunta.style.display = DisplayStyle.None;
        exibeLblNegativo();
    }
    public void Alternativa2() {
        Time.timeScale = 1f; //tira do pause
        pergunta.style.display = DisplayStyle.None;
        exibeLblPositivo();
    }
    public void Alternativa3() {
        Time.timeScale = 1f; //tira do pause
        pergunta.style.display = DisplayStyle.None;
        exibeLblNegativo();
    }
    public void Alternativa4() {
        Time.timeScale = 1f; //tira do pause
        pergunta.style.display = DisplayStyle.None;
        exibeLblNegativo();
    }

    public void exibeLblPositivo() {
        var root = uiDocument.rootVisualElement;
        lblPositivo.style.display = DisplayStyle.Flex;

        // Agenda uma execução para daqui a 2000 milissegundos (2 segundos)
        root.schedule.Execute(() => {
            lblPositivo.style.display = DisplayStyle.None; // Exemplo: esconder o feedback
        }).StartingIn(2000);
    }

    public void exibeLblNegativo() {
        var root = uiDocument.rootVisualElement;
        lblNegativo.style.display = DisplayStyle.Flex;

        // Agenda uma execução para daqui a 2000 milissegundos (2 segundos)
        root.schedule.Execute(() => {
            lblNegativo.style.display = DisplayStyle.None; // Exemplo: esconder o feedback
        }).StartingIn(2000);
    }
}
