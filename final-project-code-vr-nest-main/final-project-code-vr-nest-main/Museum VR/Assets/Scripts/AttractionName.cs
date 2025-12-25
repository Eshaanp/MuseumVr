using UnityEngine;

public class AttractionName : MonoBehaviour
{
    //Giving each attraction another unique tag
    public enum StatueType
    {
        StatueOfLiberty,
        Parthenon,
        PyramidsOfGiza,
        LeaningTowerOfPisa,
        TajMahal,
        HagiaSophia,
        Triceratops,
        Attalus,
        Beethoven,
        Moai,
        Sphinx,
        AmenhotepIII,
        Horus,
        EgyptianDog,
        Nefertiti,
        Anubis,
        MonaLisa,
        BirthOfVenus,
        PersOfMem,
        StaryNight,
        CreationOfAdam,
        Guernica,
        Wave,
        LastSuper
    }


    public StatueType selectedStatue;

    //if true, its current hunt answer
    public bool huntClue = false;

}
