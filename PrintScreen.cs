using System;
using System.Collections.Generic;
using System.Text;

namespace CSProject2
{
	internal class PrintScreen
	{
		//프로그래밍에서 이름을 지을 때에
		//띄어쓰기가 안되니까 대신 => _를 쓰거나 
		//스페이스로 띄어쓰기를 하는 게 아니라 => Shift로 띄어쓰기를 한다!
		//캐릭터생성
		//캐릭터쌩성? 대문자가 안돼..
		//캐릭터_생성
		//마우스를 올리면 진명이 나옴 => 얘를 사용하려면 진명이 있어야 함!
		//public  : 공공의   << 누구든지 나에게 부탁할 수 있다!
		//private : 개인적인 << 남이 나한테 감히 명령으로 할 수 없는 것
		//			모든 기능에 기본 탑재!
		public static void ShowTitle()
		{
			//Background : 배경
			//배경 색깔!
			//Foreground : 앞면 => 글자
			//콘솔의        앞면색상은 콘솔색상에
			//Console => 제어판
			//Write => 글을 적다
			//Line => 한 줄
			//제어판에 글을 한 줄 적다
			//		의
			//		.
			//몬스터.공격(대상) 몬스터의 공격!
			녹색();
			Console.WriteLine("==============================");
			노랑();
			//한 줄 : Line => 없애보기!
			Console.Write("         MY ");
			빨강();
			Console.Write("FIRST ");
			파랑();
			Console.WriteLine("GAME        ");
			녹색();
			Console.WriteLine("==============================");
		}

		static void 녹색()
		{
			Console.ForegroundColor = ConsoleColor.DarkGreen;
		}
		static void 노랑()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
		}
		static void 빨강()
		{
			Console.ForegroundColor = ConsoleColor.DarkRed;
		}
		static void 파랑()
		{
			Console.ForegroundColor = ConsoleColor.Blue;
		}
	}
}
