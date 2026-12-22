#include <objc/objc.h>
#include <stdio.h>
#include <string.h>
#include <math.h>
#include <stdlib.h>
typedef struct{double x,y;} Point;
typedef struct{double w,h;} Size;
typedef struct{Point origin; Size size;} Rect;
typedef unsigned long U;
typedef long I;
__attribute__((objc_root_class))
@interface NSObject
+ (id)alloc;
- (id)init;
- (void)setValue:(id)value forKey:(id)key;
- (BOOL)isKindOfClass:(id)c;
+ (id)class;
@end
@interface NSString:NSObject
+(id)stringWithUTF8String:(const char*)s;
-(const char*)UTF8String;
@end
@interface NSNumber:NSObject
+(id)numberWithBool:(BOOL)b;
@end
@interface NSURL:NSObject
- (id)URLByDeletingLastPathComponent;
@end
@interface NSBundle:NSObject
+(id)mainBundle;
-(NSURL*)URLForResource:(id)name withExtension:(id)ext;
@end
@interface NSTimer:NSObject
+(id)scheduledTimerWithTimeInterval:(double)d target:(id)t selector:(SEL)s userInfo:(id)info repeats:(BOOL)repeat;
@end
@interface NSApplication:NSObject
+(NSApplication*)sharedApplication;
-(BOOL)setActivationPolicy:(I)p;
-(void)activateIgnoringOtherApps:(BOOL)flag;
-(void)setDelegate:(id)delegate;
-(void)run;
-(void)terminate:(id)obj;
@end
@interface NSColor:NSObject
+(id)clearColor;
@end
@interface NSScreen:NSObject
+(NSScreen*)mainScreen;
-(Rect)visibleFrame;
@end
@interface NSEvent:NSObject
+(Point)mouseLocation;
@end
@interface NSWindow:NSObject
-(id)initWithContentRect:(Rect)frame styleMask:(U)style backing:(U)backing defer:(BOOL)d;
-(void)setFrame:(Rect)frame display:(BOOL)d;
-(void)setFrameOrigin:(Point)point;
-(Rect)frame;
-(void)setOpaque:(BOOL)opaque;
-(void)setHasShadow:(BOOL)shadow;
-(void)setBackgroundColor:(id)color;
-(void)setContentView:(id)view;
-(void)setLevel:(I)level;
-(void)setReleasedWhenClosed:(BOOL)b;
-(void)makeKeyAndOrderFront:(id)sender;
-(void)setIgnoresMouseEvents:(BOOL)flag;
-(void)setAcceptsMouseMovedEvents:(BOOL)flag;
-(NSScreen*)screen;
-(void)center;
@end
@interface Panel:NSWindow
@end
@implementation Panel
-(BOOL)canBecomeKeyWindow{return YES;}
-(BOOL)canBecomeMainWindow{return YES;}
@end
@interface WKUserContentController:NSObject
-(void)addScriptMessageHandler:(id)o name:(id)n;
@end
@interface WKWebViewConfiguration:NSObject
-(WKUserContentController*)userContentController;
@end
@interface WKWebView:NSObject
-(id)initWithFrame:(Rect)frame configuration:(id)cfg;
-(void)setAutoresizingMask:(U)mask;
-(id)loadFileURL:(NSURL*)u allowingReadAccessToURL:(NSURL*)p;
-(void)evaluateJavaScript:(id)script completionHandler:(id)completion;
@end
@interface Message:NSObject
-(id)body;
@end
#define S(x) [NSString stringWithUTF8String:(x)]
static double limit(double a,double lo,double hi){return fmax(lo,fmin(hi,a));}
static Rect area(Panel* w){ NSScreen* screen=[w screen];if(!screen)screen=[NSScreen mainScreen];return [screen visibleFrame]; }
static NSApplication *app;
static Panel *win;
static WKWebView *web;
static int active=0,top=1,held=0,menu=0,speech=0,ignored=0;
static double pet=172;
@interface Companion:NSObject
@end
@implementation Companion
-(void)applicationDidFinishLaunching:(id)notification{
 Rect r={{0,0},{520,600}};
 win=[[Panel alloc] initWithContentRect:r styleMask:0 backing:2 defer:NO];
 [win setReleasedWhenClosed:NO];[win setOpaque:NO];[win setHasShadow:NO];
 [win setBackgroundColor:[NSColor clearColor]];[win setLevel:3];
 [win setAcceptsMouseMovedEvents:YES];
 WKWebViewConfiguration* cfg=[[WKWebViewConfiguration alloc]init];
 [[cfg userContentController]addScriptMessageHandler:self name:S("prism")];
 web=[[WKWebView alloc]initWithFrame:r configuration:cfg];
 [web setValue:[NSNumber numberWithBool:NO] forKey:S("drawsBackground")];
 [web setAutoresizingMask:18];
 [win setContentView:web];[win center];
 NSURL* url=[[NSBundle mainBundle]URLForResource:S("index") withExtension:S("html")];
 if(!url){[app terminate:nil];return;}
 [web loadFileURL:url allowingReadAccessToURL:[url URLByDeletingLastPathComponent]];
 [win makeKeyAndOrderFront:nil];[app activateIgnoringOtherApps:YES];
 [NSTimer scheduledTimerWithTimeInterval:0.033 target:self selector:@selector(tick:) userInfo:nil repeats:YES];
}
-(void)tick:(id)timer{
 if(!active)return;
 Rect r=[win frame],a=area(win);Point p=[NSEvent mouseLocation];
 double x=p.x-r.origin.x,y=r.size.h-(p.y-r.origin.y);
 int outside=fabs(x-152)>pet*.49||y<306-pet*1.04;
 int shouldIgnore=outside&&!held&&!speech&&!menu;
 if(shouldIgnore!=ignored){ignored=shouldIgnore;[win setIgnoresMouseEvents:(BOOL)ignored];}
 char js[224];
 snprintf(js,sizeof js,"window.prismPointer&&window.prismPointer(%.1f,%.1f,%.1f,%.1f,%.1f,%.1f)",x,y,r.origin.x-a.origin.x,a.origin.y+a.size.h-r.origin.y-r.size.h,a.size.w,a.size.h);
 [web evaluateJavaScript:S(js) completionHandler:nil];
}
-(void)userContentController:(id)controller didReceiveScriptMessage:(Message*)msg{
 id body=[msg body];if(![body isKindOfClass:[NSString class]])return;
 const char *s=[body UTF8String];if(!s)return;
 char key[16]={0};double x=0,y=0;int n=sscanf(s,"%15s %lf %lf",key,&x,&y);
 if(n<1||!isfinite(x)||!isfinite(y))return;
 Rect a=area(win);
 if(!strcmp(key,"quit")){[app terminate:nil];return;}
 if(!strcmp(key,"top")){top=!top;[win setLevel:top?3:0];return;}
 if(!strcmp(key,"hold"))held=x==1;
 if(!strcmp(key,"menu"))menu=x==1;
 if(!strcmp(key,"speech"))speech=x==1;
 if(!strcmp(key,"ready")||!strcmp(key,"size")){
   pet=limit(x,120,232);
   if(!active){
     active=1;
     Rect r={{a.origin.x+a.size.w-304,a.origin.y+10},{304,310}};
     [win setFrame:r display:YES];
   }else{
     Rect r=[win frame];
     [win setFrameOrigin:(Point){limit(r.origin.x,a.origin.x,a.origin.x+a.size.w-304),limit(r.origin.y,a.origin.y,a.origin.y+a.size.h-310)}];
   }
 }
 if(!strcmp(key,"move")&&active&&n==3){
   [win setFrameOrigin:(Point){a.origin.x+limit(x,pet/2-152,a.size.w-152-pet/2),a.origin.y+a.size.h-310-limit(y,pet-306,a.size.h-310)}];
 }
}
@end
int main(void){
 @autoreleasepool{
  app=[NSApplication sharedApplication];[app setActivationPolicy:0];
  Companion *delegate=[[Companion alloc]init];
  [app setDelegate:delegate];[app run];
 }
 return 0;
}
