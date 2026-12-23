using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class HoverDropdownTests
    {
        static readonly Rect Trigger=new(20,10,80,30);
        static readonly Rect Panel=new(5,45,120,80);

        [Test]
        public void RequiresMoreThanThreeTenthsOnOneTrigger()
        {
            var h=new HoverDropdown();
            h.Begin(this,Trigger.center,1,1);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,new Vector2(22,12),1.3,2);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,new Vector2(93,37),1.301,3);
            Assert.True(h.Show(Trigger,Panel));
        }

        [Test]
        public void PassingThroughOrReturningEarlyRestartsDelay()
        {
            var h=new HoverDropdown();
            h.Begin(this,Trigger.center,0,1);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,Panel.center,.3,2);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,Trigger.center,.4,3);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,Trigger.center,.6,4);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,Trigger.center,.701,5);
            Assert.True(h.Show(Trigger,Panel));
        }

        [Test]
        public void OpenPanelOwnsItsGapAndAllRowsUntilExit()
        {
            var h=new HoverDropdown();
            h.Begin(this,Trigger.center,0,1);
            h.Show(Trigger,Panel);
            h.Begin(this,Trigger.center,.31,2);
            Assert.True(h.Show(Trigger,Panel));
            int frame=3;
            foreach (var p in new[]{new Vector2(80,42),Panel.min,Panel.center,Panel.max-Vector2.one,Trigger.center})
            {
                h.Begin(this,p,frame,frame++);
                Assert.False(h.Show(Panel,new Rect(5,130,120,80)));
                Assert.True(h.Show(Trigger,Panel));
            }
            h.Begin(this,new Vector2(6,42),9,frame++);
            Assert.False(h.Show(Trigger,Panel));
            h.Begin(this,Trigger.center,10,frame);
            Assert.False(h.Show(Trigger,Panel));
        }

        [Test]
        public void SwitchingTargetsRequiresFreshHover()
        {
            var h=new HoverDropdown();
            var other=new Rect(100,10,80,30);
            h.Begin(this,Trigger.center,0,1);
            h.Show(Trigger,Panel);
            h.Begin(this,other.center,.25,2);
            Assert.False(h.Show(Trigger,Panel));
            Assert.False(h.Show(other,Panel));
            h.Begin(this,other.center,.45,3);
            Assert.False(h.Show(other,Panel));
            h.Begin(this,other.center,.56,4);
            Assert.True(h.Show(other,Panel));
        }

        [Test]
        public void ClickOpensImmediatelyAndMenuSwitchCloses()
        {
            var h=new HoverDropdown();
            h.Begin(this,Trigger.center,0,1);
            Assert.True(h.Show(Trigger,Panel,clicked:true));
            h.Begin(this,Panel.center,.1,2);
            Assert.True(h.Show(Trigger,Panel));
            h.Begin(new object(),Panel.center,.2,3);
            Assert.False(h.Show(Trigger,Panel));
        }

        [Test]
        public void SkippedScreenCannotInheritElapsedTime()
        {
            var h=new HoverDropdown();
            h.Begin(this,Trigger.center,0,1);
            h.Show(Trigger,Panel);
            h.Begin(this,Trigger.center,2,21);
            Assert.False(h.Show(Trigger,Panel));
        }

        [Test]
        public void SideHintIsStableAcrossGapButIgnoresCircularButtonCorners()
        {
            var h=new HoverDropdown();
            var side=new Rect(-84,12,101,25);
            h.Begin(this,Trigger.min,0,1);
            Assert.False(h.Show(Trigger,side,hit:false));
            h.Begin(this,Trigger.center,1,2);
            Assert.True(h.Show(Trigger,side,hit:true,clicked:true));
            h.Begin(this,new Vector2(19,20),1.1,3);
            Assert.True(h.Show(Trigger,side,hit:false));
            h.Begin(this,side.center,2,4);
            Assert.True(h.Show(Trigger,side,hit:false));
        }
    }
}
