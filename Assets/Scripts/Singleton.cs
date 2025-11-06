using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance
    {
        get
        {
            if (!_instance)
            {
                _instance = FindAnyObjectByType<T>();
            }
            
            return _instance;
        }
        private set => _instance = value;
    }
    
    private static T _instance;

    protected virtual bool CanDestroyOnLoad { get; set; } = false;
    
    protected virtual void Awake()
    {
        if (!CanDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
        
        if (_instance) return;
        
        Instance = (T)this;
    }
}