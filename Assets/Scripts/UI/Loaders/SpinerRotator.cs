using UnityEngine;
using UnityEngine.UI;

public class SpinerRotator : MonoBehaviour
{
    [SerializeField] private float m_Speed = 10f;
    [SerializeField] private Transform m_Root;
    [SerializeField] private Image m_SpinerInner;

    private void Update()
    {
        m_Root.Rotate(Vector3.forward, m_Speed * Time.deltaTime);

        if (Time.frameCount % 30 == 0)
        {
            var fillAmount = Mathf.PingPong(Time.time * 0.5f, 0.2f) + 0.1f;
            m_SpinerInner.fillAmount = fillAmount;
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}