namespace BlaisePascal.Cell.Domain
{
    public class Cell
    {
        protected int val;
        public Cell(int v)
        {
            val = v;
        }
        public Cell() : this(0) { }
        public virtual void setVal(int v)
        {
            val = v;
        }
        public virtual int getVal()
        {
            return val;
        }
        public virtual void clear()
        {
            val = 0;
        }
    }
}
