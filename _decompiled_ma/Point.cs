public struct Point(int x, int y)
{
	public int x = x;

	public int y = y;

	public static Point operator +(Point point1, Point point2)
	{
		return new Point(point1.x + point2.x, point1.y + point2.y);
	}

	public override string ToString()
	{
		return "X: " + x + " Y: " + y;
	}
}
