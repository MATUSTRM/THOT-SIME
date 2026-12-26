using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public Animator animator;


    void OnEnable()
    {
        MetaController.OnMeta += exit;
        
    }

    void OnDisable()
    {
        MetaController.OnMeta -= exit;
    }

    public void exit()
    {
        animator.Play("open_close");
    }
}
