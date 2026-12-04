using UnityEngine;
using MicrogameCourse.Framework;
using NUnit.Framework;

public class MicrogameSessionTests
{
    [Test]
    public void TickDown_TakesTheFrameTimeOff()
    {
        //Arrange
        float remaining = 60f;
        float deltaTime = 0.5f;


        //Act
        float result = MicrogameCourse.Framework.MicrogameSession.Tickdown(remaining, deltaTime);
        //Assert
        Assert.AreEqual(59.5f, result);
    }
    [TestCase(0.5f, 0.5f)]
    [TestCase(0.25f, 0.5f)]
    [TestCase(0f, 0.5f)]
    public void Tickdown_NeverGoesBelowZero(float remaining, float deltaTime)
    {
        Assert.AreEqual(0f, MicrogameSession.Tickdown(remaining, deltaTime));
    }
}
