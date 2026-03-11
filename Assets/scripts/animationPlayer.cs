using UnityEngine;

public class animationPlayer : MonoBehaviour
{
    public Animator playerAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAnimation (string animation) {
        playerAnimator.Play(animation);
    }

    public void teste() {
        Debug.Log("Testando");
    }
}
