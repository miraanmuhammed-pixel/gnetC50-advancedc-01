namespace advanced_C01.route;

public class Container<T>
{
    #region q2

   //Q2: Write a generic class Container<T> with Add and Get methods.
        
   
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            return items[index];
        }
    


    #endregion
}