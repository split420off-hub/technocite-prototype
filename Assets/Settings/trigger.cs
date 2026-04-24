using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

public class triggerreactor : MonoBehaviour
{ 
    public UnityEvent m_OnTriggersEnter;
    public UnityEvent m_OnTriggersStay;
    public UnityEvent m_OnTriggerExit;

    public void OnTriggersEnter(Collider collision)
 
    {
        Debug.Log("Test");
        m_OnTriggersEnter.Invoke();                         
    }

    public void OnTriggersStay(Collider collision)

    {
        m_OnTriggersStay.Invoke();
    }

    public void OnTrigersExit(Collider collision)

    {

        m_OnTriggerExit.Invoke();

    }









}      

