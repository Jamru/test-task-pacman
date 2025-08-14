using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    public static int scoreCount = 0;
    private void Start()
    {
        scoreCount = 0;
    }
    private void Update()
    {
        scoreText.text = "—чет: " + scoreCount;
    }
}
