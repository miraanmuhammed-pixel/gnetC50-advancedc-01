namespace advanced_C01.route;

public class InheritenceExample
{
    #region q19

    //Q19: How can you inherit from a generic class?
    //1-Close the type parameter 
    public class IntChild : Base<int> { }

    public class GenericChild<T> : Base<T> { }

  //3-  Partially close and add new type parameters:
  
  public class MixedChild<U> : Pair<string, U>
  {
      public MixedChild(string key, U value) : base(key, value) 
      {
      }
  }

    #endregion
}