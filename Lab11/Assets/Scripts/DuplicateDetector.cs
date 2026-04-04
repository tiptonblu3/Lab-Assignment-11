using System.Collections.Generic;
using UnityEngine;

public class DuplicateDetector : MonoBehaviour
{
    //Made by Jordon Dubin
    public LoginTask NameArray; //reference juan's login task
    public List<string> Selection; //Name options randomly taken from Juans firstNames Array
    
    private void SelectNames() //function to select 15 random names including duplicates
    {
        Selection = new List<string>(); 
        int count = 0; //to make sure the amount doesn't go over 15

        do 
        {
            int randomOption = Random.Range(0, LoginTask.firstNames.Length); //randomize and select from array
            Selection.Add(LoginTask.firstNames[randomOption]); //add to List from options in array
        
        count++;
        } while (count < 15);
        Debug.Log("Created the name array: " + string.Join(", ", Selection));  //outputs all of the options in the list
    }

    private void DetectReportDuplicates()
    {
        HashSet<string> UniqueNames = new HashSet<string>(); //for saving options
        HashSet<string> Duplicates = new HashSet<string>(); //for saving duplicate options to output later
        foreach (string name in Selection)
            {
                if (!UniqueNames.Add(name)) //if the name is already in UniqueNames it will add it to Duplicates list
                {
                    if (Duplicates.Add(name)){}
                }
            }

        if (Duplicates.Count > 0) // Check if there are duplicates in the duplicate Hashset
            {
                // If they are it will add each option from the HashSet to the string ReportDuplic
                string ReportDuplic = string.Join(", ", Duplicates);
                Debug.Log("The array has duplicate names: " + ReportDuplic + "."); //and output it here
            }
            else
            {
                Debug.Log("No duplicates detected."); //whem the count for the amount within the Duplicates HashSet is nothing
            }

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectNames();
        DetectReportDuplicates();
    }
}
