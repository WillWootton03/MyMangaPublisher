using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using NUnit.Framework;

namespace MyMangaPublisher.Offices.Tests
{
    public class EditorialInboxTests
    {
        [Test]
        public void OfferKeystrokesAllowOnlyAsciiDigitsAndAMoneyDecimalPoint()
        {
            for (int i=0;i<=char.MaxValue;i++)
            {
                char c=(char)i;
                bool digit="0123456789".IndexOf(c)>=0;
                if (BuildMenu.OfferCharacter(c,true)!=(digit || c=='.') ||
                    BuildMenu.OfferCharacter(c,false)!=digit)
                    Assert.Fail($"Unexpected input rule for U+{i:X4}");
            }
        }

        [TestCase("",true,true)]
        [TestCase("12",true,true)]
        [TestCase("12.",true,true)]
        [TestCase(".75",true,true)]
        [TestCase("1000000000.00",true,true)]
        [TestCase("12.345",true,false)]
        [TestCase("12.3.4",true,false)]
        [TestCase("12a",true,false)]
        [TestCase("-1",true,false)]
        [TestCase("1,00",true,false)]
        [TestCase("1e4",true,false)]
        [TestCase("12 34",true,false)]
        [TestCase("",false,true)]
        [TestCase("24",false,true)]
        [TestCase("100000",false,true)]
        [TestCase("1234567",false,false)]
        [TestCase("2.4",false,false)]
        [TestCase("12w",false,false)]
        public void OfferEditsAllowCentsOnlyForPay(string value,bool money,bool allowed) =>
            Assert.AreEqual(allowed,BuildMenu.ValidOfferEdit(value,money));

        [TestCase(0,"")]
        [TestCase(1,"")]
        [TestCase(2,"2")]
        [TestCase(10,"10")]
        [TestCase(99,"99")]
        [TestCase(100,"99+")]
        [TestCase(2000,"99+")]
        public void NotificationLabelsAreCapped(int count,string label) =>
            Assert.AreEqual(label,BuildMenu.UnreadLabel(count));

        [Test]
        public void AllQualityScoresUseSixEqualBandsIncludingTheEndpoints()
        {
            int[] start={0,17,34,50,67,84,101};
            for (int band=0;band<6;band++)
                for (int i=start[band];i<start[band+1];i++)
                    Assert.AreEqual(band,BuildMenu.QualityBand(i),"Score "+i);
        }

        [Test]
        public void StudioRelationshipUsesFiveBands()
        {
            int[] start={0,20,40,60,80,101};
            for (int band=0;band<5;band++)
                for (int i=start[band];i<start[band+1];i++)
                    Assert.AreEqual(band,BuildMenu.RelationshipBand(i),"Score "+i);
        }

        [Test]
        public void InboxKeepsRenewalsFirstAndOnlyIncludesPlayerOffers()
        {
            Opportunity Make(bool renewal=false,bool player=true)
            {
                var o=new Opportunity { renewal=renewal };
                o.bids.Add(new Offer { player=player });
                return o;
            }
            var a=Make();
            var b=Make(true);
            var c=Make();
            var d=Make(true);
            var hidden=Make(true,false);
            var incoming=new List<Opportunity>{a,b,hidden,c,d};
            var visible=new List<Opportunity>();
            BuildMenu.GatherPitches(incoming,visible);
            CollectionAssert.AreEqual(new[]{b,d,a,c},visible);
            b.bids.Clear();
            BuildMenu.GatherPitches(incoming,visible);
            CollectionAssert.AreEqual(new[]{d,a,c},visible);
            incoming.Clear();
            BuildMenu.GatherPitches(incoming,visible);
            Assert.IsEmpty(visible);
        }

        [Test]
        public void CoverRollIsStableAndRespondsToThePitch()
        {
            const string artist="eead8a577e714cb5b668e76022965ff4";
            int seed=BuildMenu.CoverSeed(artist,Genre.Shojo,0,-1);
            Assert.AreEqual(seed,BuildMenu.CoverSeed(artist,Genre.Shojo,0,-1));
            Assert.AreNotEqual(seed,BuildMenu.CoverSeed(artist,Genre.Shojo,0,2));
            Assert.AreNotEqual(seed,BuildMenu.CoverSeed(artist,Genre.Shonen,0,-1));
        }
    }
}
