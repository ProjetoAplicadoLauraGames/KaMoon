using UnityEngine;
using System.Collections;
using TMPro;

public class CableIndicator : MonoBehaviour, IInteragivel
{

    [SerializeField] private TextMeshProUGUI textoJogador;
    private float typingSpeed = 0.04f;
    [SerializeField] private Puzzle_Sintonizador puzzleRadio;

    [SerializeField] private PuzzleCabosTV puzzleCabos;

    public void Interagir()
    {
        if (!puzzleRadio.puzzleResolvido)
        {
            StartCoroutine(TypeTextRoutine("This radio is broken, we need to fix it first."));
        }
        else
        {
            StartCoroutine(TypeTextRoutine("The radio seems to indicate the number " + (puzzleCabos.indiceCaboCorreto + 1) + "."));
        }
    }




    private IEnumerator TypeTextRoutine(string textToType)
    {
        textoJogador.text = textToType;
        textoJogador.maxVisibleCharacters = 0;

        // Força o TMP a calcular quantos caracteres visíveis existem (ignorando tags)
        textoJogador.ForceMeshUpdate();
        int totalVisibleCharacters = textoJogador.textInfo.characterCount;

        for (int i = 0; i <= totalVisibleCharacters; i++)
        {
            textoJogador.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }
        yield return new WaitForSeconds(2f);
        StartCoroutine(FadeOutTextRoutine());
    }

    private IEnumerator FadeOutTextRoutine()
    {
        // Força o TMP a calcular quantos caracteres visíveis existem (ignorando tags)
        textoJogador.ForceMeshUpdate();
        int totalVisibleCharacters = textoJogador.textInfo.characterCount;

        for (int i = totalVisibleCharacters - 1; i >= 0; i--)
        {
            textoJogador.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }
        textoJogador.text = "";
    }
}
