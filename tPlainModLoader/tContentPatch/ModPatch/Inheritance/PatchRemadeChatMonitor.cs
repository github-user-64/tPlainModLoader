using Microsoft.Xna.Framework;
using tContentPatch.ModLoad;

namespace tContentPatch
{
    /// <summary/>
    public abstract class PatchRemadeChatMonitor : ModType
    {
        /// <summary/>
        public virtual void DrawChatPrefix(bool drawingPlayerChat) { }
        /// <summary/>
        public virtual void DrawChatPostfix(bool drawingPlayerChat) { }
        /// <summary/>
        public virtual void AddNewMessagePrefix(ref string text, Color color, int widthLimitInPixels = -1) { }
    }
}
