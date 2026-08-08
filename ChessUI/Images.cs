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
        private static readonly Dictionary<PieceType, ImageSource> whiteSources = new()
        {
            { PieceType.Pawn,   LoadImage("Asset/PawnW.png") },
            { PieceType.Bishop, LoadImage("Asset/BishopW.png") },
            { PieceType.Knight, LoadImage("Asset/KnightW.png") },
            { PieceType.Rook,   LoadImage("Asset/RookW.png") },
            { PieceType.Queen,  LoadImage("Asset/QueenW.png") },
            { PieceType.King,   LoadImage("Asset/KingW.png") }
        };

        private static readonly Dictionary<PieceType, ImageSource> blackSources = new()
        {
            { PieceType.Pawn,   LoadImage("Asset/PawnB.png") },
            { PieceType.Bishop, LoadImage("Asset/BishopB.png") },
            { PieceType.Knight, LoadImage("Asset/KnightB.png") },
            { PieceType.Rook,   LoadImage("Asset/RookB.png") },
            { PieceType.Queen,  LoadImage("Asset/QueenB.png") },
            { PieceType.King,   LoadImage("Asset/KingB.png") }
        };
        //loads image from file path
        private static ImageSource LoadImage(string filePath)
        {
            return new BitmapImage(new Uri(filePath, UriKind.Relative));
        }
        //returns image source for given piece
        public static ImageSource? GetImage(Piece? piece)
        {
            if (piece == null)
            {
                return null;
            }

            return GetImage(piece.Color, piece.Type);
        }
        //returns image source for given color and piece type
        public static ImageSource GetImage(Player color, PieceType type)
        {
            return color switch
            {
                Player.White => whiteSources[type],
                Player.Black => blackSources[type],
                _ => throw new ArgumentOutOfRangeException(nameof(color), color, "A piece must be white or black.")
            };
        }
    }
}
