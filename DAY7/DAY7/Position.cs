using System;
using System.Collections.Generic;
using System.Text;

namespace DAY7
{
    public enum PositionHint
    {
        BETWEEN,
        FROM,
        AT,
        NOT_SET
    }
    public class Position
    {
        public int x;
        public int y;
        public PositionHint hint;
        public string hintA;
        public string hintB;
        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
            hint = PositionHint.NOT_SET;
            hintA = "";
            hintB = "";
        }

        public void setHint(PositionHint hint)
        {
            this.hint = hint;
        }
        public void setHint(PositionHint hint, string hintA, string hintB)
        {
            this.hint = hint;
            this.hintA = hintA;
            this.hintB = hintB;
        }
    }
}
