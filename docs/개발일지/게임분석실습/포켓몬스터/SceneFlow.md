# 내 게임에 몇개의 장면이 있으면 좋을까 ? 




타이틀   : PocketMonConsole
게임     :  Field와 Battle이 있어야 숲을 돌아다니다가 인카운트를 만나면 사전에 정의된 몬스터들을 랜덤으로 만난다 
상점 : 포켓몬 볼 같은 파는 특정 지역이 있는데 그 지점에 들어가면 상점 씬으로 변경이 되고 나갈수있다 

결과     : 

장면을 나누었다! 연결. 어떤 재미를 부여하면 될까 ? 


//SRP 단일 책임 원칙 

class SceneManger
{
    Scene 현재;
    Scene 다음;
    
    // 현재 실행중인 씬을 다음 씬으로 변경하라 기능 <- 함수 "이름"? 반환?"

}

abstract class Scene 
{
    Enter() / Update() Exit()
}

class titleScene : 타이틀은 엔터할때 뭐 해야할까 뭘 갱신하고 뭘 나갈때 해야 하는가 ? 
{
    public override : Enter(){ // }
}
class FieldScene

class BattleSCene