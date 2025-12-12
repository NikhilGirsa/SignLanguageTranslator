using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the 3D avatar's animations for sign language gestures
/// </summary>
[RequireComponent(typeof(Animator))]
public class AvatarAnimationController : MonoBehaviour
{
    [Tooltip("The animator component of the avatar")]
    private Animator animator;

    [Tooltip("Default animation to play when idle")]
    public string idleAnimationName = "Idle";
    
    [Tooltip("Transition speed between animations")]
    public float transitionDuration = 0.1f;

    public bool showDebugLogs = true;

    private Dictionary<string, AnimationClip> animationClips;
    private string currentAnimation = "";

    void Awake()
    {
        animator = GetComponent<Animator>();
        InitializeAnimationClips();
    }

    void Start()
    {
        // Start with idle animation
        PlayIdleAnimation();
    }

    /// <summary>
    /// Initializes the dictionary of available animation clips
    /// </summary>
    private void InitializeAnimationClips()
    {
        animationClips = new Dictionary<string, AnimationClip>();

        if (animator.runtimeAnimatorController != null)
        {
            Debug.Log("=== Available Animations ===");
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (!animationClips.ContainsKey(clip.name))
                {
                    animationClips.Add(clip.name, clip);
                    Debug.Log($"✓ Registered animation: '{clip.name}'");
                }
            }
            Debug.Log($"=== Total: {animationClips.Count} animations ===");
        }
        else
        {
            Debug.LogWarning("No Animator Controller assigned to avatar!");
        }
    }

    /// <summary>
    /// Plays a sign language animation
    /// </summary>
    public void PlaySignAnimation(string animationName, float speed = 1.0f)
    {
        if (string.IsNullOrEmpty(animationName))
        {
            Debug.LogWarning("Animation name is empty!");
            return;
        }

        if (animationClips.ContainsKey(animationName))
        {
            animator.speed = speed;
            animator.CrossFade(animationName, transitionDuration);
            currentAnimation = animationName;

            if (showDebugLogs)
                Debug.Log($"Playing animation: {animationName} at speed {speed}x");
        }
        else
        {
            Debug.LogWarning($"Animation '{animationName}' not found! Playing idle instead.");
            PlayIdleAnimation();
        }
    }

    /// <summary>
    /// Returns to idle animation
    /// </summary>
    public void PlayIdleAnimation()
    {
        if (!string.IsNullOrEmpty(idleAnimationName))
        {
            animator.speed = 1.0f;
            animator.CrossFade(idleAnimationName, transitionDuration);
            currentAnimation = idleAnimationName;
        }
    }

    /// <summary>
    /// Gets the duration of a specific animation
    /// </summary>
    public float GetAnimationDuration(string animationName)
    {
        if (animationClips.ContainsKey(animationName))
        {
            return animationClips[animationName].length;
        }
        
        // Default duration if animation not found
        return 1.0f;
    }

    /// <summary>
    /// Checks if an animation exists
    /// </summary>
    public bool HasAnimation(string animationName)
    {
        return animationClips.ContainsKey(animationName);
    }

    /// <summary>
    /// Gets the currently playing animation name
    /// </summary>
    public string GetCurrentAnimation()
    {
        return currentAnimation;
    }

    /// <summary>
    /// Sets the animation speed
    /// </summary>
    public void SetAnimationSpeed(float speed)
    {
        animator.speed = Mathf.Clamp(speed, 0.1f, 3.0f);
    }

    /// <summary>
    /// Lists all available animations (for debugging)
    /// </summary>
    public void ListAvailableAnimations()
    {
        Debug.Log("=== Available Animations ===");
        foreach (var kvp in animationClips)
        {
            Debug.Log($"- {kvp.Key} (Duration: {kvp.Value.length:F2}s)");
        }
    }

    /// <summary>
    /// Pauses the current animation
    /// </summary>
    public void PauseAnimation()
    {
        animator.speed = 0f;
    }

    /// <summary>
    /// Resumes the paused animation
    /// </summary>
    public void ResumeAnimation()
    {
        animator.speed = 1f;
    }
}
