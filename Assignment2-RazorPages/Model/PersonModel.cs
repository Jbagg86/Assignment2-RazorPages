namespace Assignment2_RazorPages.Models 
{
    /*- Add a Model
    - Add a Models folder.
    - Right click on project in solution explorer and select Add > New Folder.
    - Add a PersonModel class to your Models folder.
    - Right click on project in solution explorer and select Add > New Class…
    - PersonModel should have a public string Name property.
    - Note string does not have ? after it meaning this is not nullable so you need to provide a default value.  I suggest = “”;
    - PersonModel should have a public int Age property. */
    public class PersonModel
    {
        public string Name { get; set; } = "";   
        public int Age { get; set; }
    }
}
