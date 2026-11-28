using Xunit;
using Retail.Domain;
public class OrderTests {
 [Fact] public void CalculatesTotal()=>Assert.Equal(25m,new Order("Tea",2,12.5m).Total);
 [Theory][InlineData(0)][InlineData(-1)] public void RejectsInvalidQuantity(int q)=>Assert.Throws<ArgumentException>(()=>new Order("Tea",q,1));
 [Fact] public void CompletesPendingOrder(){var o=new Order("Tea",1,1);o.ChangeStatus(OrderStatus.Completed);Assert.Equal(OrderStatus.Completed,o.Status);}
 [Fact] public void RejectsSecondTransition(){var o=new Order("Tea",1,1);o.ChangeStatus(OrderStatus.Cancelled);Assert.Throws<InvalidOperationException>(()=>o.ChangeStatus(OrderStatus.Completed));}
}
