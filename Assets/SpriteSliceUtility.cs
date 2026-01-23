//----------------------------------------------------------------------------------------------------------------------------------------------------------
// Static utility class for slicing sprites into grid pieces at runtime
//----------------------------------------------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


public static class SpriteSliceUtility
{
    /// <summary>
    /// Slice a sprite into a grid of smaller sprites
    /// </summary>
    /// <param name="sourceSprite">The sprite to slice</param>
    /// <param name="width">Number of columns to slice into</param>
    /// <param name="height">Number of rows to slice into</param>
    /// <returns>List of sliced sprites, ordered left-to-right, top-to-bottom</returns>
    public static List<Sprite> SliceSprite(Sprite sourceSprite, int width, int height)
    {
        if (sourceSprite == null)
        {
            Debug.LogError("SpriteSliceUtility: Source sprite is null!");
            return new List<Sprite>();
        }

        if (width < 1 || height < 1)
        {
            Debug.LogError("SpriteSliceUtility: Columns and rows must be at least 1!");
            return new List<Sprite>();
        }

        List<Sprite> slicedSprites = new List<Sprite>();
        Texture2D sourceTexture = sourceSprite.texture;

        // Check if texture is readable
        if (!sourceTexture.isReadable)
        {
            Debug.LogError("SpriteSliceUtility: Source texture must be readable! Enable 'Read/Write' in texture import settings.");
            return new List<Sprite>();
        }

        // Get the sprite's rect within the texture (handles sprite atlases)
        Rect spriteRect = sourceSprite.rect;
        float spriteWidth = spriteRect.width;
        float spriteHeight = spriteRect.height;

        // Calculate piece dimensions using floating point for accuracy
        float pieceWidthF = spriteWidth / width;
        float pieceHeightF = spriteHeight / height;

        // Slice the sprite - iterate bottom-to-top, left-to-right (starting from bottom-left corner)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Calculate exact pixel boundaries for this piece
                int startX = Mathf.RoundToInt(spriteRect.x + x * pieceWidthF);
                int endX = Mathf.RoundToInt(spriteRect.x + (x + 1) * pieceWidthF);
                int startY = Mathf.RoundToInt(spriteRect.y + y * pieceHeightF);
                int endY = Mathf.RoundToInt(spriteRect.y + (y + 1) * pieceHeightF);

                int pieceWidth = endX - startX;
                int pieceHeight = endY - startY;

                // Clamp to texture boundaries
                startX = Mathf.Clamp(startX, 0, sourceTexture.width);
                startY = Mathf.Clamp(startY, 0, sourceTexture.height);
                pieceWidth = Mathf.Min(pieceWidth, sourceTexture.width - startX);
                pieceHeight = Mathf.Min(pieceHeight, sourceTexture.height - startY);

                // Create rect for this piece
                Rect pieceRect = new Rect(startX, startY, pieceWidth, pieceHeight);

                // Create pivot at top-left (0, 1) for easy positioning
                Vector2 pivot = new Vector2(0.5f, 0.5f);

                // Create the new sprite
                Sprite pieceSprite = Sprite.Create(
                    sourceTexture,
                    pieceRect,
                    pivot,
                    sourceSprite.pixelsPerUnit
                );

                pieceSprite.name = $"{sourceSprite.name}_piece_{x}x{y}";
                slicedSprites.Add(pieceSprite);
            }
        }

        return slicedSprites;
    }

    /// <summary>
    /// Slice a sprite into a grid and return as 2D array for easier grid access
    /// </summary>
    /// <param name="sourceSprite">The sprite to slice</param>
    /// <param name="width">Number of columns to slice into</param>
    /// <param name="height">Number of rows to slice into</param>
    /// <returns>2D array of sliced sprites [row, column]</returns>
    public static Sprite[,] SliceSpriteToGrid(Sprite sourceSprite, int width, int height)
    {
        List<Sprite> slicedList = SliceSprite(sourceSprite, width, height);

        if (slicedList.Count == 0)
            return new Sprite[0, 0];

        Sprite[,] grid = new Sprite[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x, y] = slicedList[x + y * width];
            }
        }

        return grid;
    }

    /// <summary>
    /// Slice a texture directly into sprites (when you don't have a sprite reference)
    /// </summary>
    /// <param name="sourceTexture">The texture to slice</param>
    /// <param name="columns">Number of columns to slice into</param>
    /// <param name="rows">Number of rows to slice into</param>
    /// <param name="pixelsPerUnit">Pixels per unit for the created sprites</param>
    /// <returns>List of sliced sprites, ordered left-to-right, top-to-bottom</returns>
    public static List<Sprite> SliceTexture(Texture2D sourceTexture, int columns, int rows, float pixelsPerUnit = 100f)
    {
        if (sourceTexture == null)
        {
            Debug.LogError("SpriteSliceUtility: Source texture is null!");
            return new List<Sprite>();
        }

        if (columns < 1 || rows < 1)
        {
            Debug.LogError("SpriteSliceUtility: Columns and rows must be at least 1!");
            return new List<Sprite>();
        }

        // Check if texture is readable
        if (!sourceTexture.isReadable)
        {
            Debug.LogError("SpriteSliceUtility: Source texture must be readable! Enable 'Read/Write' in texture import settings.");
            return new List<Sprite>();
        }

        List<Sprite> slicedSprites = new List<Sprite>();

        float textureWidth = sourceTexture.width;
        float textureHeight = sourceTexture.height;

        // Calculate piece dimensions using floating point for accuracy
        float pieceWidthF = textureWidth / columns;
        float pieceHeightF = textureHeight / rows;

        // Slice the texture - iterate top-to-bottom, left-to-right
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                // Calculate exact pixel boundaries for this piece
                int startX = Mathf.RoundToInt(x * pieceWidthF);
                int endX = Mathf.RoundToInt((x + 1) * pieceWidthF);
                int startY = Mathf.RoundToInt((rows - y - 1) * pieceHeightF);
                int endY = Mathf.RoundToInt((rows - y) * pieceHeightF);

                int pieceWidth = endX - startX;
                int pieceHeight = endY - startY;

                // Clamp to texture boundaries
                startX = Mathf.Clamp(startX, 0, sourceTexture.width);
                startY = Mathf.Clamp(startY, 0, sourceTexture.height);
                pieceWidth = Mathf.Min(pieceWidth, sourceTexture.width - startX);
                pieceHeight = Mathf.Min(pieceHeight, sourceTexture.height - startY);

                // Create rect for this piece
                Rect pieceRect = new Rect(startX, startY, pieceWidth, pieceHeight);

                // Create pivot at top-left (0, 1) for easy positioning
                Vector2 pivot = new Vector2(0.5f, 0.5f);

                // Create the new sprite
                Sprite pieceSprite = Sprite.Create(
                    sourceTexture,
                    pieceRect,
                    pivot,
                    pixelsPerUnit
                );

                pieceSprite.name = $"{sourceTexture.name}_piece_{x}x{y}";
                slicedSprites.Add(pieceSprite);
            }
        }

        return slicedSprites;
    }

    /// <summary>
    /// Slice a sprite into a grid of smaller sprites asynchronously (one piece per frame)
    /// </summary>
    /// <param name="sourceSprite">The sprite to slice</param>
    /// <param name="width">Number of columns to slice into</param>
    /// <param name="height">Number of rows to slice into</param>
    /// <param name="onProgress">Optional callback for progress (0-1)</param>
    /// <returns>List of sliced sprites, ordered left-to-right, bottom-to-top</returns>
    public static async Task<List<Sprite>> SliceSpriteAsync(Sprite sourceSprite, int width, int height, System.Action<float> onProgress = null, Action<Sprite> onFirstPieceCut = null)
    {
        if (sourceSprite == null)
        {
            Debug.LogError("SpriteSliceUtility: Source sprite is null!");
            return new List<Sprite>();
        }

        if (width < 1 || height < 1)
        {
            Debug.LogError("SpriteSliceUtility: Columns and rows must be at least 1!");
            return new List<Sprite>();
        }

        List<Sprite> slicedSprites = new List<Sprite>();
        Texture2D sourceTexture = sourceSprite.texture;

        // Check if texture is readable
        if (!sourceTexture.isReadable)
        {
            Debug.LogError("SpriteSliceUtility: Source texture must be readable! Enable 'Read/Write' in texture import settings.");
            return new List<Sprite>();
        }

        // Get the sprite's rect within the texture (handles sprite atlases)
        Rect spriteRect = sourceSprite.rect;
        float spriteWidth = spriteRect.width;
        float spriteHeight = spriteRect.height;

        // Calculate piece dimensions using floating point for accuracy
        float pieceWidthF = spriteWidth / width;
        float pieceHeightF = spriteHeight / height;

        int totalPieces = width * height;
        int currentPiece = 0;

        // Slice the sprite - iterate bottom-to-top, left-to-right (starting from bottom-left corner)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Calculate exact pixel boundaries for this piece
                int startX = Mathf.RoundToInt(spriteRect.x + x * pieceWidthF);
                int endX = Mathf.RoundToInt(spriteRect.x + (x + 1) * pieceWidthF);
                int startY = Mathf.RoundToInt(spriteRect.y + y * pieceHeightF);
                int endY = Mathf.RoundToInt(spriteRect.y + (y + 1) * pieceHeightF);

                int pieceWidth2 = endX - startX;
                int pieceHeight2 = endY - startY;

                // Clamp to texture boundaries
                startX = Mathf.Clamp(startX, 0, sourceTexture.width);
                startY = Mathf.Clamp(startY, 0, sourceTexture.height);
                pieceWidth2 = Mathf.Min(pieceWidth2, sourceTexture.width - startX);
                pieceHeight2 = Mathf.Min(pieceHeight2, sourceTexture.height - startY);

                // Create rect for this piece
                Rect pieceRect = new Rect(startX, startY, pieceWidth2, pieceHeight2);

                // Create pivot at center
                Vector2 pivot = new Vector2(0.5f, 0.5f);

                // Create the new sprite
                Sprite pieceSprite = Sprite.Create(
                    sourceTexture,
                    pieceRect,
                    pivot,
                    sourceSprite.pixelsPerUnit
                );

                pieceSprite.name = $"{sourceSprite.name}_piece_{x}x{y}";
                slicedSprites.Add(pieceSprite);

                currentPiece++;
                onProgress?.Invoke((float)currentPiece / totalPieces);
                if (currentPiece == 1)
                {
                    onFirstPieceCut?.Invoke(pieceSprite);
                }

                // Wait for next frame
                await TaskEx.NextFrame();
            }
        }

        return slicedSprites;
    }

    /// <summary>
    /// Slice a sprite into a grid asynchronously and return as 2D array
    /// </summary>
    /// <param name="sourceSprite">The sprite to slice</param>
    /// <param name="width">Number of columns to slice into</param>
    /// <param name="height">Number of rows to slice into</param>
    /// <param name="onProgress">Optional callback for progress (0-1)</param>
    /// <returns>2D array of sliced sprites [x, y]</returns>
    public static async Task<Sprite[,]> SliceSpriteToGridAsync(Sprite sourceSprite, int width, int height, System.Action<float> onProgress = null, Action<Sprite> onFirstPieceCut = null)
    {
        List<Sprite> slicedList = await SliceSpriteAsync(sourceSprite, width, height, onProgress, onFirstPieceCut);

        if (slicedList.Count == 0)
            return new Sprite[0, 0];

        Sprite[,] grid = new Sprite[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x, y] = slicedList[x + y * width];
            }
        }

        return grid;
    }

    /// <summary>
    /// Slice a texture directly into sprites asynchronously (one piece per frame)
    /// </summary>
    /// <param name="sourceTexture">The texture to slice</param>
    /// <param name="columns">Number of columns to slice into</param>
    /// <param name="rows">Number of rows to slice into</param>
    /// <param name="pixelsPerUnit">Pixels per unit for the created sprites</param>
    /// <param name="onProgress">Optional callback for progress (0-1)</param>
    /// <returns>List of sliced sprites</returns>
    public static async Task<List<Sprite>> SliceTextureAsync(Texture2D sourceTexture, int columns, int rows, float pixelsPerUnit = 100f, System.Action<float> onProgress = null)
    {
        if (sourceTexture == null)
        {
            Debug.LogError("SpriteSliceUtility: Source texture is null!");
            return new List<Sprite>();
        }

        if (columns < 1 || rows < 1)
        {
            Debug.LogError("SpriteSliceUtility: Columns and rows must be at least 1!");
            return new List<Sprite>();
        }

        // Check if texture is readable
        if (!sourceTexture.isReadable)
        {
            Debug.LogError("SpriteSliceUtility: Source texture must be readable! Enable 'Read/Write' in texture import settings.");
            return new List<Sprite>();
        }

        List<Sprite> slicedSprites = new List<Sprite>();

        float textureWidth = sourceTexture.width;
        float textureHeight = sourceTexture.height;

        // Calculate piece dimensions using floating point for accuracy
        float pieceWidthF = textureWidth / columns;
        float pieceHeightF = textureHeight / rows;

        int totalPieces = columns * rows;
        int currentPiece = 0;

        // Slice the texture - iterate top-to-bottom, left-to-right
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                // Calculate exact pixel boundaries for this piece
                int startX = Mathf.RoundToInt(x * pieceWidthF);
                int endX = Mathf.RoundToInt((x + 1) * pieceWidthF);
                int startY = Mathf.RoundToInt((rows - y - 1) * pieceHeightF);
                int endY = Mathf.RoundToInt((rows - y) * pieceHeightF);

                int pieceWidth2 = endX - startX;
                int pieceHeight2 = endY - startY;

                // Clamp to texture boundaries
                startX = Mathf.Clamp(startX, 0, sourceTexture.width);
                startY = Mathf.Clamp(startY, 0, sourceTexture.height);
                pieceWidth2 = Mathf.Min(pieceWidth2, sourceTexture.width - startX);
                pieceHeight2 = Mathf.Min(pieceHeight2, sourceTexture.height - startY);

                // Create rect for this piece
                Rect pieceRect = new Rect(startX, startY, pieceWidth2, pieceHeight2);

                // Create pivot at center
                Vector2 pivot = new Vector2(0.5f, 0.5f);

                // Create the new sprite
                Sprite pieceSprite = Sprite.Create(
                    sourceTexture,
                    pieceRect,
                    pivot,
                    pixelsPerUnit
                );

                pieceSprite.name = $"{sourceTexture.name}_piece_{x}x{y}";
                slicedSprites.Add(pieceSprite);

                currentPiece++;
                onProgress?.Invoke((float)currentPiece / totalPieces);

                // Wait for next frame
                await TaskEx.NextFrame();
            }
        }

        return slicedSprites;
    }
}
