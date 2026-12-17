//개념에 대한 선언
//사용하는 방법에 대한 이야기
//뭐가 뭔지

//게임을 한다면 나열하는 이유가 있겠지....
enum CrowdControl
{
    Stun, Airborne, siow, Fear, Silence, Blind, Daze, Root,
}

//패시브가 / 군중 제오가 몇 초 남았을까?
//군중제어와 시간을 따로 관리하는 것은 옮은 일일까?
//cc기   Slow
//cc기   Silence
//cc기   Fear
//float  99초
//float  5초
//float  180초
//위쪽에서 만든 CrowdComtrol은 개념이고
//이걸 실체화하기 위한 또 다른 개념을 만들어보죠
//틀정한 요소들을 모아서 똑같은 구조로 된 정보를 만들고 싶다!
//structure 구조물
//Duration 내구성 => 지속
//구조물의 내용을 채우기 위해선 종류도 안쪽에 만들어야 하지만
//어떤 종류인지만 쓰면 안되고 => 이름도 적어줘야 한다!
//struct 라고 하는 친구의 Field가 된다!
//구조채 만들면 이 안에 있는ㅇ 것들이 한 번에 쫙 만들어진다!
struct CCDuration
{
    public CrowdControl type;
    public float value;
    public float time;
}

//캐릭터
//저희가 만드는 개념들은 모드 "변수"로 만들어줄 수 있다!
//값 / 참조
class unit
{
    CCDuration curCC;
    public float curHP, maxHP;
    public float moveSpeed;
    public bool isAlive;
}