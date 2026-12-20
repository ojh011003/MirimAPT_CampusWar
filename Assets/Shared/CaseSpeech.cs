internal enum CaseLine
{
    Intro, Lost, Ask, Yes, No, StartWalk, Hall, Basement, Silent, Wait, LostGuard, Car, Key, Deny, Lead, Door, Doubt, Hurry, Inside, Latch, Stare, Reveal, Flee, Half, Banished, Dead, Empty, Mistake, Early, Survived, Stop, Shadow, Done
}

internal readonly struct CaseSpeech
{
    public readonly string Speaker, EnglishSpeaker, Korean, English;

    CaseSpeech(string speaker, string englishSpeaker, string korean, string english)
    {
        Speaker = speaker;
        EnglishSpeaker = englishSpeaker;
        Korean = korean;
        English = english;
    }

    public static CaseSpeech Get(CaseLine id) => id switch
    {
        CaseLine.Intro => new("아저씨", "Man", "경비 아저씨, 잠깐 시간 좀 됩니까?", "Officer, do you have a moment?"),
        CaseLine.Lost => new("아저씨", "Man", "제가 차 키를 잃어버려서요.", "I've lost my car key."),
        CaseLine.Ask => new("아저씨", "Man", "지하 주차장에 떨어뜨린 것 같은데, 같이 좀 찾아주시죠.", "I think I dropped it in the underground garage. Could you help me look?"),
        CaseLine.Yes => new("아저씨", "Man", "감사합니다. 이쪽으로 오시면 됩니다.", "Thank you. This way, please."),
        CaseLine.No => new("아저씨", "Man", "잠깐이면 되는데… 정말 안 되겠습니까?", "It'll only take a moment… Are you sure?"),
        CaseLine.StartWalk => new("아저씨", "Man", "오늘 차를 좀 늦게 빼야 해서 말입니다.", "I need to move my car late tonight."),
        CaseLine.Hall => new("아저씨", "Man", "이 아파트에서 오래 일하셨습니까?", "Have you worked here long?"),
        CaseLine.Basement => new("아저씨", "Man", "밤에는 여기 오는 사람이 거의 없더라고요.", "Hardly anyone comes down here at night."),
        CaseLine.Silent => new("아저씨", "Man", "왜 그러십니까?", "Is something wrong?"),
        CaseLine.Wait => new("아저씨", "Man", "이쪽입니다. 얼른 오시죠.", "This way. Come along, please."),
        CaseLine.LostGuard => new("아저씨", "Man", "경비 아저씨? 어디 가십니까?", "Officer? Where are you going?"),
        CaseLine.Car => new("아저씨", "Man", "제 차가 이 근처에 있었는데…", "My car was around here somewhere…"),
        CaseLine.Key => new("경비원", "Guard", "여기 차 밑에 키가 떨어져 있는데?", "There's a key under this car."),
        CaseLine.Deny => new("아저씨", "Man", "아, 그건 제 것이 아닙니다.", "Oh, that one isn't mine."),
        CaseLine.Lead => new("아저씨", "Man", "생각해 보니까 저쪽에 떨어뜨린 것 같습니다.", "Come to think of it, I may have dropped it over there."),
        CaseLine.Door => new("아저씨", "Man", "저 안쪽까지 같이 들어가 주시죠.", "Please come inside with me."),
        CaseLine.Doubt => new("아저씨", "Man", "왜 그러십니까? 저 못 믿으세요?", "What's wrong? Don't you trust me?"),
        CaseLine.Hurry => new("아저씨", "Man", "금방이면 됩니다. 들어오세요.", "It'll only take a moment. Come in."),
        CaseLine.Inside => new("아저씨", "Man", "여기까지 와주셔서 감사합니다.", "Thank you for coming all this way."),
        CaseLine.Latch => new("아저씨", "Man", "그런데 말입니다.", "There's just one thing."),
        CaseLine.Stare => new("아저씨", "Man", "이번 경비원은 참 말을 잘 듣네요.", "This guard certainly does as he's told."),
        CaseLine.Reveal => new("귀신", "Ghost", "너도 여기서 죽는 거야.", "You're going to die here too."),
        CaseLine.Flee => new("귀신", "Ghost", "어디 가? 아직 일이 안 끝났잖아.", "Where are you going? We aren't done yet."),
        CaseLine.Half => new("귀신", "Ghost", "이제 네가 여기 남을 차례야.", "Now it's your turn to stay here."),
        CaseLine.Banished => new("귀신", "Ghost", "너도… 결국 돌아오게 될 거야…", "You… will come back here in the end…"),
        CaseLine.Dead => new("귀신", "Ghost", "다음 경비원은 언제 오려나.", "Wonder when the next guard will come."),
        CaseLine.Empty => new("경비원", "Guard", "부적이 없어…", "I'm out of charms…"),
        CaseLine.Mistake => new("경비원", "Guard", "잠깐, 사람이었어?", "Wait, that was a person?"),
        CaseLine.Early => new("경비원", "Guard", "역시 사람이 아니었어.", "I knew he wasn't human."),
        CaseLine.Survived => new("경비원", "Guard", "죽을 뻔했네…", "I almost died…"),
        CaseLine.Stop => new("경비원", "Guard", "아무래도 돌아가는 게 좋겠어.", "I'd better turn back."),
        CaseLine.Shadow => new("경비원", "Guard", "뭔가 이상한데…", "Something's wrong…"),
        CaseLine.Done => new("경비원", "Guard", "이걸로 하나 끝났군.", "That's one job finished."),
        _ => throw new System.ArgumentOutOfRangeException(nameof(id))
    };
}
