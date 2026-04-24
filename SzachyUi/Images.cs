using ChessLogic;
using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
//class responsible for loading images
namespace SzachyUi
{
    public static class Images
    {
        private static readonly Dictionary<Piece_Type, ImageSource> whiteSources = new()
        {
            { Piece_Type.Pawn,   LoadImage("Asset/PawnW.png") },
            { Piece_Type.Bishop, LoadImage("Asset/BishopW.png") },
            { Piece_Type.Knight, LoadImage("Asset/KnightW.png") },
            { Piece_Type.Rook,   LoadImage("Asset/RookW.png") },
            { Piece_Type.Queen,  LoadImage("Asset/QueenW.png") },
            { Piece_Type.King,   LoadImage("Asset/KingW.png") }
        };

        private static readonly Dictionary<Piece_Type, ImageSource> blackSources = new()
        {
            { Piece_Type.Pawn,   LoadImage("Asset/PawnB.png") },
            { Piece_Type.Bishop, LoadImage("Asset/BishopB.png") },
            { Piece_Type.Knight, LoadImage("Asset/KnightB.png") },
            { Piece_Type.Rook,   LoadImage("Asset/RookB.png") },
            { Piece_Type.Queen,  LoadImage("Asset/QueenB.png") },
            { Piece_Type.King,   LoadImage("Asset/KingB.png") }
        };
        //loads image from file path
        private static ImageSource LoadImage(string filePath)
        {
            return new BitmapImage(new Uri(filePath, UriKind.Relative));
        }
        //returns image source for given piece
        public static ImageSource GetImage(Piece piece)
        {
            if (piece == null)
            {
                return null;
            }

            return GetImage(piece.Color, piece.Type);
        }
        //returns image source for given color and piece type
        public static ImageSource GetImage(Player color, Piece_Type type)
        {
            return color switch
            {
                Player.White => whiteSources[type],
                Player.Black => blackSources[type],
                _ => null
            };
        }
    }
}