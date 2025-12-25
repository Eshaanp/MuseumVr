using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class HuntManager : MonoBehaviour
{

    //Main scavenger hunt functions

    public int gameLength = 10;
    public AttractionName StatueOfLiberty;
    public AttractionName Parthenon;
    public AttractionName PyramidsOfGiza;
    public AttractionName LeaningTowerOfPisa;
    public AttractionName TajMahal;
    public AttractionName HagiaSophia;
    public AttractionName Triceratops;
    public AttractionName Attalus;
    public AttractionName Beethoven;
    public AttractionName Moai;
    public AttractionName Sphinx;
    public AttractionName AmenhotepIII;
    public AttractionName Horus;
    public AttractionName EgyptianDog;
    public AttractionName Nefertiti;
    public AttractionName Anubis;
    public AttractionName MonaLisa;
    public AttractionName BirthOfVenus;
    public AttractionName PersOfMem;        
    public AttractionName StaryNight;       
    public AttractionName CreationOfAdam;
    public AttractionName Guernica;
    public AttractionName Wave;             
    public AttractionName LastSuper;

    public TextMeshProUGUI clueText;

    public GameObject Button;

    public AudioSource answerAudio;
    public AudioSource winAudio;
    private void Start()
    {
       // StartCoroutine(PickCluesSequentially());
    }
    
    //Shuffles and picks clues for round, and begins game
    public IEnumerator PickCluesSequentially()
    {
        //shuffle
        List<string> tenClues = shuffleClues();

        foreach (string clue in tenClues)
        {
            AttractionName currentAttraction = GetAttractionByName(clue);
            if (currentAttraction != null)
            {
                currentAttraction.huntClue = true;
                clueText.text = clue;
                //wait until huntClue becomes false
                yield return new WaitUntil(() => currentAttraction.huntClue == false);
                answerAudio.Play();
            }
        }
        Button.SetActive(true);
        winAudio.Play();
        clueText.text = "Fantastic Job!";
    }

    //map string names to AttractionName variables
    private AttractionName GetAttractionByName(string name)
    {
        switch (name)
        {
            case "A towering green symbol of freedom holding a torch high above the harbor.": return StatueOfLiberty;
            case "An ancient Greek temple dedicated to Athena, standing atop a rocky hill.": return Parthenon;
            case "A massive trio of ancient tombs built for pharaohs on the desert sands.": return PyramidsOfGiza;
            case "A famous Italian tower known for leaning dramatically to one side.": return LeaningTowerOfPisa;
            case "A white marble mausoleum built by an emperor for his beloved queen.": return TajMahal;
            case "A domed architectural wonder that served as a church, mosque, and museum.": return HagiaSophia;
            case "A three-horned dinosaur known for its large frill and gentle strength.": return Triceratops;
            case "An ancient Greek king who stands watching over the marketplace": return Attalus;
            case "A legendary composer who couldn't hear his own masterpieces.": return Beethoven;
            case "A giant stone statue from Easter Island with a long face and strong jawline.": return Moai;
            case "A mythical creature with a human head and lions body guarding ancient secrets.": return Sphinx;
            case "A Egyptian statue of a pharaoh, once standing at the entrance of his temple.": return AmenhotepIII;
            case "A falcon-headed Egyptian god associated with the sky and kingship.": return Horus;
            case "A sleek, loyal Egyptian canine often connected with protection and the afterlife.": return EgyptianDog;
            case "An elegant queen of Egypt known for her iconic bust and timeless beauty.": return Nefertiti;
            case "A jackal-headed god who watched over mummification and the journey to the afterlife.": return Anubis;

            case "A mysterious portrait of a woman whose subtle smile has puzzled viewers for centuries.": return MonaLisa;
            case "A depiction of a goddess rising from the sea, celebrated for its flowing beauty and mythic style.": return BirthOfVenus;
            case "A dreamlike landscape where clocks melt and time seems to lose all meaning.": return PersOfMem;
            case "A swirling night sky full of motion painted over a quiet village.": return StaryNight;
            case "A powerful fresco showing the moment life is given from one hand to another.": return CreationOfAdam;
            case "A chaotic scene capturing the horrors and tragedy of war.": return Guernica;
            case "A dramatic, towering ocean wave curling toward small boats below.": return Wave;
            case "A famous depiction of Jesus and his disciples sharing their final meal together.": return LastSuper;
            default: return null;
        }

    }

    //method shuffle clues and prints list up to max Size
    private List<string> shuffleClues()
    {

        List<string> attractions = new List<string>()
        {
            "A towering green symbol of freedom holding a torch high above the harbor.",                       // Statue of Liberty
            "An ancient Greek temple dedicated to Athena, standing atop a rocky hill.",                        // Parthenon
            "A massive trio of ancient tombs built for pharaohs on the desert sands.",                         // Pyramids of Giza
            "A famous Italian tower known for leaning dramatically to one side.",                              // Leaning Tower of Pisa
            "A white marble mausoleum built by an emperor for his beloved queen.",                             // Taj Mahal
            "A domed architectural wonder that served as a church, mosque, and museum.",                       // Hagia Sophia
            "A three-horned dinosaur known for its large frill and gentle strength.",                          // Triceratops
            "An ancient Greek king who stands watching over the marketplace.",                                 // Attalus
            "A legendary composer who could not hear his own masterpieces.",                                    // Beethoven
            "A giant stone statue from Easter Island with a long face and strong jawline.",                    // Moai
            "A mythical creature with a human head and lions body guarding ancient secrets.",                  // Sphinx
            "A Egyptian statue of a pharaoh, once standing at the entrance of his temple.",                    // Amenhotep III
            "A falcon-headed Egyptian god associated with the sky and kingship.",                              // Horus
            "A sleek, loyal Egyptian canine often connected with protection and the afterlife.",               // Egyptian Dog
            "An elegant queen of Egypt known for her iconic bust and timeless beauty.",                        // Nefertiti
            "A jackal-headed god who watched over mummification and the journey to the afterlife.",            // Anubis

            "A mysterious portrait of a woman whose subtle smile has puzzled viewers for centuries.",           // Mona Lisa
            "A depiction of a goddess rising from the sea, celebrated for its flowing beauty and mythic style.", // Birth of Venus
            "A dreamlike landscape where clocks melt and time seems to lose all meaning.",                     // Persistence of Memory
            "A swirling night sky full of motion painted over a quiet village.",                               // Starry Night
            "A powerful fresco showing the moment life is given from one hand to another.",                    // Creation of Adam
            "A chaotic scene capturing the horrors and tragedy of war.",                                        // Guernica
            "A dramatic, towering ocean wave curling toward small boats below.",                                // The Great Wave
            "A famous depiction of Jesus and his disciples sharing their final meal together."                 // Last Supper
        };



        // Shuffle
        for (int i = 0; i < attractions.Count; i++)
        {
            int rand = Random.Range(i, attractions.Count);
            (attractions[i], attractions[rand]) = (attractions[rand], attractions[i]);
        }

        // Now pick the first 10
        return attractions.GetRange(0, gameLength);




    }


}
