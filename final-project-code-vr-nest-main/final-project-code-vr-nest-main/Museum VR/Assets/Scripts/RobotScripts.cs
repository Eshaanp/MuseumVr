using TMPro;
using UnityEngine;
using System.Collections;
public class RobotScripts : MonoBehaviour
{
    //ai logic, sets dialogue options to one of two text boxes

    public string dialogue = "";
    public string dialogue2 = "";

    //private AttractionName attractionName;
    //public bool isTalking = false;

    public TextMeshProUGUI speechBox1;
    public TextMeshProUGUI speechBox2;

    public AudioSource robotSpeech;
    void Start()
    {
        speechBox1.gameObject.SetActive(false);
        speechBox2.gameObject.SetActive(false);
    }

   
    void Update()
    {
        speechBox1.text = dialogue;
        speechBox2.text = dialogue2;

    }

    //prints text boxes, each 6 seconds apart
    private IEnumerator showSpeech()
    {
        robotSpeech.Play();
        speechBox1.gameObject.SetActive(true);
        speechBox2.gameObject.SetActive(false);
        yield return new WaitForSeconds(6f);

        robotSpeech.Play();
        speechBox1.gameObject.SetActive(false);
        speechBox2.gameObject.SetActive(true);
        yield return new WaitForSeconds(6f);

        speechBox2.gameObject.SetActive(false);
        
    }

    //sets dialogue options depending on the Attraction Name of selected object
    public void SetDialogue(AttractionName attractionName)
    {
        if (attractionName == null)
        {
            dialogue = "test";
            dialogue2 = "null";
            return;
        }

        switch (attractionName.selectedStatue)
        {
            case AttractionName.StatueType.StatueOfLiberty:
                dialogue = "Here we have the Statue of Liberty, gifted to the United States by France in 1886. It stands as a symbol of freedom, democracy, and friendship between nations.";
                dialogue2 = "The statue’s torch represents enlightenment—guiding people toward liberty. In the real world, she stands on Liberty Island in New York Harbor, welcoming millions of visitors each year.";
                break;

            case AttractionName.StatueType.Parthenon:
                dialogue = "You are looking at the Parthenon, an ancient Greek temple built in the 5th century BCE atop the Acropolis in Athens. It was dedicated to Athena, the goddess of wisdom and war.";
                dialogue2 = "The Parthenon is admired for its perfect proportions and advanced engineering. Even today, it remains one of the greatest achievements of classical architecture.";
                break;

            case AttractionName.StatueType.PyramidsOfGiza:
                dialogue = "These are the Pyramids of Giza, built over 4,500 years ago as monumental tombs for Egyptian pharaohs.";
                dialogue2 = "The Great Pyramid was the tallest man-made structure on Earth for more than 3,800 years. Their precise alignment and massive stone blocks continue to amaze historians.";
                break;

            case AttractionName.StatueType.LeaningTowerOfPisa:
                dialogue = "Here we have the Leaning Tower of Pisa, famous for its iconic tilt caused by weak soil beneath its foundation during early construction.";
                dialogue2 = "Engineers later stabilized it, but the tilt remains part of its charm. It serves as the bell tower for the cathedral beside it.";
                break;

            case AttractionName.StatueType.TajMahal:
                dialogue = "This is the Taj Mahal, a masterpiece of Mughal architecture built in the 1600s in Agra, India. It was commissioned by Emperor Shah Jahan for his wife Mumtaz Mahal.";
                dialogue2 = "Its perfect symmetry, glowing white marble, and breathtaking beauty make it one of the most iconic symbols of eternal love.";
                break;

            case AttractionName.StatueType.HagiaSophia:
                dialogue = "You’re viewing the Hagia Sophia, a marvel of Byzantine engineering completed in 537 CE. It served as a cathedral and later as a mosque.";
                dialogue2 = "Its massive central dome was a groundbreaking architectural achievement and remains one of the most impressive interior spaces in the world.";
                break;

            case AttractionName.StatueType.Triceratops:
                dialogue = "This is a Triceratops skeleton, representing one of the most recognizable dinosaurs of the late Cretaceous period.";
                dialogue2 = "Its three horns and large frilled skull likely helped with defense and display. Despite being a herbivore, it was well protected.";
                break;

            case AttractionName.StatueType.Attalus:
                dialogue = "Here you see a statue of Attalus, a ruler from the Hellenistic period who governed the Kingdom of Pergamon.";
                dialogue2 = "Statues like this honored kings and military leaders and reflect Greek values of realism and idealized human form.";
                break;

            case AttractionName.StatueType.Beethoven:
                dialogue = "This sculpture represents Ludwig van Beethoven, one of the most influential composers in Western music history.";
                dialogue2 = "Despite losing his hearing, he created groundbreaking works that shaped the transition from classical to romantic music.";
                break;

            case AttractionName.StatueType.Moai:
                dialogue = "These are Moai statues, carved by the Rapa Nui people of Easter Island between the 13th and 16th centuries. They represent ancestral chiefs.";
                dialogue2 = "Their oversized heads, long ears, and massive forms are iconic examples of Polynesian art and symbolize protection and authority.";
                break;

            case AttractionName.StatueType.Sphinx:
                dialogue = "You are looking at the Great Sphinx, one of the oldest and largest statues ever carved. It has the body of a lion and the head of a pharaoh.";
                dialogue2 = "Built around 2500 BCE, it guards the Giza Plateau and remains mysterious, especially regarding the origins of its missing nose.";
                break;

            case AttractionName.StatueType.AmenhotepIII:
                dialogue = "This statue depicts Amenhotep III, the ninth pharaoh of Egypt’s 18th dynasty. His reign marked a golden age of peace and wealth.";
                dialogue2 = "Many great temples and sculptures were created during his prosperous rule, showcasing the artistry of ancient Egypt.";
                break;

            case AttractionName.StatueType.Horus:
                dialogue = "This figure represents Horus, the ancient Egyptian god of the sky, commonly shown as a falcon or a man with a falcon’s head.";
                dialogue2 = "Horus symbolized kingship and protection. Pharaohs believed they were the living embodiment of Horus on Earth.";
                break;

            case AttractionName.StatueType.EgyptianDog:
                dialogue = "This statue represents a sacred Egyptian dog, often linked to Anubis or other protective spirits. Dogs were highly valued.";
                dialogue2 = "They symbolized loyalty, guidance, and protection, especially in the context of tombs and dangerous spiritual journeys.";
                break;

            case AttractionName.StatueType.Nefertiti:
                dialogue = "This is Nefertiti, one of ancient Egypt's most famous queens, celebrated for her beauty, power, and influence.";
                dialogue2 = "The iconic bust of Nefertiti is considered a masterpiece of ancient art due to its delicate detail and lifelike craftsmanship.";
                break;

            case AttractionName.StatueType.Anubis:
                dialogue = "Here we have Anubis, the ancient Egyptian god of mummification and the afterlife. He is usually depicted with the head of a jackal.";
                dialogue2 = "Anubis protected tombs and guided souls into the next world. His presence ensured a safe passage into the afterlife.";
                break;

            case AttractionName.StatueType.MonaLisa:
                dialogue = "This is the Mona Lisa, painted by Leonardo da Vinci in the early 1500s. It's one of the most famous artworks in the world.";
                dialogue2 = "Its mysterious smile and detailed realism have fascinated viewers for centuries. It is housed in the Louvre Museum in Paris.";
                break;

            case AttractionName.StatueType.BirthOfVenus:
                dialogue = "You're looking at The Birth of Venus, painted by Sandro Botticelli in the 1480s. It shows the goddess Venus emerging from the sea.";
                dialogue2 = "The artwork is celebrated for its beauty, flowing lines, and mythological symbolism.";
                break;

            case AttractionName.StatueType.PersOfMem: // Persistence of Memory
                dialogue = "This is The Persistence of Memory by Salvador Dali, known for its surreal melting clocks.";
                dialogue2 = "The painting explores the fluid nature of time and reality, blending dreamlike imagery with symbolism.";
                break;

            case AttractionName.StatueType.StaryNight:
                dialogue = "You are viewing Starry Night, one of Vincent van Gogh's most iconic paintings. It depicts a swirling night sky over a quiet village.";
                dialogue2 = "Its dramatic brushstrokes and vibrant forms capture emotion and movement in a unique, expressive style.";
                break;

            case AttractionName.StatueType.CreationOfAdam:
                dialogue = "This is The Creation of Adam, painted by Michelangelo on the ceiling of the Sistine Chapel in the early 1500s.";
                dialogue2 = "It illustrates the biblical moment when God gives life to Adam, symbolized by their nearly touching hands.";
                break;

            case AttractionName.StatueType.Guernica:
                dialogue = "This is Guernica by Pablo Picasso, painted in response to the bombing of the town of Guernica during the Spanish Civil War.";
                dialogue2 = "Its distorted figures and monochrome palette express the horrors of war and the suffering it causes.";
                break;

            case AttractionName.StatueType.Wave: // The Great Wave off Kanagawa
                dialogue = "You're looking at The Great Wave off Kanagawa, a famous woodblock print by Hokusai created in the 1830s.";
                dialogue2 = "Its dramatic composition and bold lines capture the power of nature and have become iconic in Japanese art.";
                break;

            case AttractionName.StatueType.LastSuper:
                dialogue = "This is The Last Supper by Leonardo da Vinci, painted in the late 1400s. It portrays Jesus and his disciples during their final meal.";
                dialogue2 = "The painting is praised for its composition, perspective, and emotional storytelling.";
                break;

            default:
                dialogue = "Information not available.";
                dialogue2 = "";
                break;
        }

        //makes robot talk
        StartCoroutine(showSpeech());

    }






}
