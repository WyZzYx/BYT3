

using NUnit.Framework;

namespace BYT3
{
    public class Tests
    {
        private const double Tolerance = 0.001;

        private readonly IShape sphere = new Sphere(5);

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(Tolerance));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(Tolerance));
        }


        [Test]
        public void TestCylinderCalculateArea()
        {
            IShape cylinder = new Cylinder(3, 7);
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(Tolerance));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            IShape cylinder = new Cylinder(3, 7);
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(Tolerance));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            IShape rectangle = new Rectangle(4, 8);
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.0).Within(Tolerance));
        }

        [Test]
        public void TestRectangleVolumeIsZero()
        {
            IShape rectangle = new Rectangle(4, 8);
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.0).Within(Tolerance));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            IShape cube = new Cube(4);
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.0).Within(Tolerance));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            IShape cube = new Cube(4);
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.0).Within(Tolerance));
        }


        [Test]
        public void TestSphereWithRadiusZeroHasZeroAreaAndVolume()
        {
            IShape zeroSphere = new Sphere(0);
            Assert.That(zeroSphere.CalculateArea(), Is.EqualTo(0.0).Within(Tolerance));
            Assert.That(zeroSphere.CalculateVolume(), Is.EqualTo(0.0).Within(Tolerance));
        }

        [Test]
        public void TestRectangleWithZeroSideHasZeroArea()
        {
            IShape rect = new Rectangle(0, 10);
            Assert.That(rect.CalculateArea(), Is.EqualTo(0.0).Within(Tolerance));
        }
    }
}
