using NUnit.Framework;
using System.Collections.Generic;
using System.Xml.XPath;
using UnityEngine;

public class Game
{
    private int censoredGrade;
    private int censoredBaseGrade;

    private Document document;
    private Sprite gameCover;
    private List<Sprite> gameImages;

    public Game()
    {
        GameManager.singleton.configureRandomGame(this);
    }

    public Document getDocument() { return document; }
    public Sprite getGameCover() { return gameCover; }
    public List<Sprite> getGameImages() { return gameImages; }

    public void setDocument(string document) { this.document = new Document(document); }
    public void setGameCover(Sprite gameCover) { this.gameCover = gameCover; }
    public void setGameImages(List<Sprite> gameImages) { this.gameImages = gameImages; }
}
