//gggggggggggggggg

using System;
using System.Xml.Linq;
public class Player
{
    // TODO: add four public auto-properties { get; set; }
    // Id (int), Name (string), Score (int), Level (int)
    // Empty constructor: the JSON deserializer needs this one
    public Player() { }
    // TODO: add a constructor Player(int id, string name, int score, int level)
    // that sets the four properties
    public override string ToString()
    {
        return $"{Id,-6}{Name,-10}{Score,7}{Level,7}";
    }
}

//hhhhhhhh