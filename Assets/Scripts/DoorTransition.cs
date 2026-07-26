using UnityEngine;

public class DoorTransition : MonoBehaviour
{
    public Animator anim;

    public void BecomeTrans()
    {
        anim.SetTrigger("trans");
    }

    public void Explode()
    {
        anim.SetTrigger("explode");
    }
}
