using UnityEngine;

[System.Serializable]
public class HatSet
{
    public string nazwaCzapki;
    public Sprite[] klatkiCzapki;
}

public class PlayerBuilder : MonoBehaviour
{
    //³adny nag³ówek!
    [Header("Renderery")]
    public SpriteRenderer hatRenderer;
    public SpriteRenderer bodyRenderer;

    [Header("Zasoby Animacji")]
    public Sprite[] bodyFrames; // 3 klatki cia³a
    public HatSet[] allHats; //pobieranie zestawów czapek z klasy HatSet

    [Header("Sterowanie (dla Animatora)")]
    public int animationFrame;  // T¹ liczb¹ bêdzie sterowa³ Animator (0, 1, 2)

    public int currentHatIndex = 0;





    public void ZmienHat()
    {
        //zmiana indexu zeby nie wychodzil poza liste
        currentHatIndex++;
        if (currentHatIndex >= allHats.Length)
        {
            currentHatIndex = 0;
        }
    }

    private void LateUpdate()
    {
        //jeœli animacja istnieje
        if (bodyFrames.Length > 0)
        {
            //sprite pasuj¹cy do klatki animacji
            bodyRenderer.sprite = bodyFrames[animationFrame];
        }

        // Ustawiamy klatkê aktualnie wybranej czapki
        if (allHats.Length > 0 && allHats[currentHatIndex].klatkiCzapki.Length > 0)
        {
            hatRenderer.sprite = allHats[currentHatIndex].klatkiCzapki[animationFrame];
        }
    }
}
