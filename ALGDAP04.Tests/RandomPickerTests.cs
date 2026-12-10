using ALGDAP04.Collections;
using ALGDAP04.SocialMedia;

namespace ALGDAP04.Tests;

public class RandomPickerTests
{
    [Fact]
    public void PickReturnsAPostAtTheChosenIndex()
    {
        var picker = new RandomPicker<Post>(new LastIndexRandom());
        picker.Add(new Post(1, "Alice", "Hello!"));
        var lastPost = new Post(2, "Bob", "Another post");
        picker.Add(lastPost);

        Assert.Equal(lastPost, picker.Pick());
    }

    [Fact]
    public void PickCanReturnTheSameItemMoreThanOnce()
    {
        var picker = new RandomPicker<int>();
        picker.Add(42);

        Assert.Equal(42, picker.Pick());
        Assert.Equal(42, picker.Pick());
    }

    [Fact]
    public void PickFromAnEmptyListThrows()
    {
        var picker = new RandomPicker<Post>();

        Assert.Throws<InvalidOperationException>(() => picker.Pick());
    }

    private sealed class LastIndexRandom : Random
    {
        public override int Next(int maxValue) => maxValue - 1;
    }
}
